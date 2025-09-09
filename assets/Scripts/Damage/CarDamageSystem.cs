using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarDamageSystem : MonoBehaviour
{
    [Header("Damage Settings")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float damageThreshold = 5f; // Minimum collision force to cause damage
    public float maxDamagePerHit = 25f;
    
    [Header("Visual Damage")]
    public GameObject[] damagePrefabs; // Dents, scratches, broken parts
    public Transform[] damagePoints; // Where damage can appear
    public Material[] damagedMaterials; // Materials with damage textures
    public Renderer carBodyRenderer;
    
    [Header("Mechanical Damage")]
    public bool canEngineBreak = true;
    public bool canWheelsBreak = true;
    public bool canLightsBreak = true;
    
    [Header("Performance Impact")]
    [Range(0f, 1f)]
    public float speedReductionPerDamage = 0.01f;
    [Range(0f, 1f)]
    public float handlingReductionPerDamage = 0.015f;
    
    [Header("Audio")]
    public AudioSource damageAudioSource;
    public AudioClip[] collisionSounds;
    public AudioClip engineDamageSound;
    public AudioClip glassBreakSound;
    
    [Header("Effects")]
    public ParticleSystem smokeEffect;
    public ParticleSystem sparkEffect;
    public ParticleSystem glassShatterEffect;
    
    // Components
    private AdvancedCarController carController;
    private Rigidbody carRigidbody;
    private List<GameObject> activeDamageObjects = new List<GameObject>();
    
    // Damage states
    private bool engineDamaged = false;
    private bool[] wheelsDamaged = new bool[4];
    private bool[] lightsDamaged = new bool[6]; // Front, rear, indicators
    private float originalMaxSpeed;
    private float originalHandling;
    
    // Events
    public System.Action<float> OnHealthChanged;
    public System.Action OnCarDestroyed;
    public System.Action<DamageType> OnDamageReceived;

    public enum DamageType
    {
        Collision,
        Engine,
        Wheel,
        Light,
        Body
    }

    void Start()
    {
        carController = GetComponent<AdvancedCarController>();
        carRigidbody = GetComponent<Rigidbody>();
        
        currentHealth = maxHealth;
        
        if (carController != null && carController.stats != null)
        {
            originalMaxSpeed = carController.stats.maxSpeedKPH;
            originalHandling = carController.stats.steerResponsiveness;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        float collisionForce = collision.relativeVelocity.magnitude;
        
        if (collisionForce > damageThreshold)
        {
            float damage = Mathf.Clamp(collisionForce * 2f, 0f, maxDamagePerHit);
            TakeDamage(damage, collision.contacts[0].point, DamageType.Collision);
        }
    }

    public void TakeDamage(float damage, Vector3 hitPoint, DamageType damageType)
    {
        if (currentHealth <= 0f) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        OnHealthChanged?.Invoke(currentHealth);
        OnDamageReceived?.Invoke(damageType);
        
        // Apply visual damage
        ApplyVisualDamage(hitPoint, damage);
        
        // Apply mechanical damage based on damage amount and type
        ApplyMechanicalDamage(damage, damageType);
        
        // Play damage effects
        PlayDamageEffects(hitPoint, damageType);
        
        // Update car performance
        UpdateCarPerformance();
        
        // Check if car is destroyed
        if (currentHealth <= 0f)
        {
            DestroyCar();
        }
    }

    void ApplyVisualDamage(Vector3 hitPoint, float damage)
    {
        if (damagePrefabs.Length == 0 || damagePoints.Length == 0) return;
        
        // Find closest damage point
        Transform closestPoint = damagePoints[0];
        float closestDistance = Vector3.Distance(hitPoint, closestPoint.position);
        
        foreach (Transform point in damagePoints)
        {
            float distance = Vector3.Distance(hitPoint, point.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPoint = point;
            }
        }
        
        // Spawn damage object
        if (damage > 10f && Random.Range(0f, 1f) < 0.7f)
        {
            GameObject damagePrefab = damagePrefabs[Random.Range(0, damagePrefabs.Length)];
            GameObject damageObject = Instantiate(damagePrefab, closestPoint.position, closestPoint.rotation, transform);
            activeDamageObjects.Add(damageObject);
        }
        
        // Apply damaged material
        if (damage > 15f && carBodyRenderer != null && damagedMaterials.Length > 0)
        {
            float damagePercent = 1f - (currentHealth / maxHealth);
            int materialIndex = Mathf.FloorToInt(damagePercent * damagedMaterials.Length);
            materialIndex = Mathf.Clamp(materialIndex, 0, damagedMaterials.Length - 1);
            
            carBodyRenderer.material = damagedMaterials[materialIndex];
        }
    }

    void ApplyMechanicalDamage(float damage, DamageType damageType)
    {
        float damagePercent = damage / maxHealth;
        
        // Engine damage
        if (canEngineBreak && damageType == DamageType.Collision && damage > 20f && Random.Range(0f, 1f) < damagePercent)
        {
            if (!engineDamaged)
            {
                engineDamaged = true;
                StartCoroutine(EngineSmoke());
                
                if (damageAudioSource != null && engineDamageSound != null)
                {
                    damageAudioSource.PlayOneShot(engineDamageSound);
                }
            }
        }
        
        // Wheel damage
        if (canWheelsBreak && damage > 15f && Random.Range(0f, 1f) < damagePercent * 0.5f)
        {
            int wheelIndex = Random.Range(0, 4);
            if (!wheelsDamaged[wheelIndex])
            {
                wheelsDamaged[wheelIndex] = true;
                DamageWheel(wheelIndex);
            }
        }
        
        // Light damage
        if (canLightsBreak && damage > 10f && Random.Range(0f, 1f) < damagePercent * 0.8f)
        {
            int lightIndex = Random.Range(0, lightsDamaged.Length);
            if (!lightsDamaged[lightIndex])
            {
                lightsDamaged[lightIndex] = true;
                DamageLight(lightIndex);
            }
        }
    }

    void DamageWheel(int wheelIndex)
    {
        // Reduce wheel friction or disable wheel collider
        WheelCollider[] wheels = { carController.wheelFL, carController.wheelFR, carController.wheelRL, carController.wheelRR };
        
        if (wheelIndex < wheels.Length && wheels[wheelIndex] != null)
        {
            WheelFrictionCurve friction = wheels[wheelIndex].forwardFriction;
            friction.stiffness *= 0.5f;
            wheels[wheelIndex].forwardFriction = friction;
            
            friction = wheels[wheelIndex].sidewaysFriction;
            friction.stiffness *= 0.5f;
            wheels[wheelIndex].sidewaysFriction = friction;
        }
    }

    void DamageLight(int lightIndex)
    {
        // Find and disable lights
        CarHeadlights headlights = GetComponent<CarHeadlights>();
        if (headlights != null)
        {
            headlights.DamageLight(lightIndex);
        }
    }

    void PlayDamageEffects(Vector3 hitPoint, DamageType damageType)
    {
        // Play collision sound
        if (damageAudioSource != null && collisionSounds.Length > 0)
        {
            AudioClip sound = collisionSounds[Random.Range(0, collisionSounds.Length)];
            damageAudioSource.PlayOneShot(sound);
        }
        
        // Play particle effects
        if (sparkEffect != null)
        {
            sparkEffect.transform.position = hitPoint;
            sparkEffect.Play();
        }
        
        if (damageType == DamageType.Light && glassShatterEffect != null)
        {
            glassShatterEffect.transform.position = hitPoint;
            glassShatterEffect.Play();
            
            if (damageAudioSource != null && glassBreakSound != null)
            {
                damageAudioSource.PlayOneShot(glassBreakSound);
            }
        }
    }

    void UpdateCarPerformance()
    {
        if (carController == null || carController.stats == null) return;
        
        float healthPercent = currentHealth / maxHealth;
        
        // Reduce speed based on damage
        float speedReduction = (1f - healthPercent) * speedReductionPerDamage * 100f;
        carController.stats.maxSpeedKPH = originalMaxSpeed * (1f - speedReduction);
        
        // Reduce handling based on damage
        float handlingReduction = (1f - healthPercent) * handlingReductionPerDamage;
        carController.stats.steerResponsiveness = originalHandling * (1f - handlingReduction);
        
        // Engine damage effects
        if (engineDamaged)
        {
            carController.stats.motorTorque *= 0.7f;
        }
    }

    IEnumerator EngineSmoke()
    {
        if (smokeEffect != null)
        {
            smokeEffect.Play();
            
            while (engineDamaged && currentHealth > 0f)
            {
                yield return new WaitForSeconds(1f);
            }
            
            smokeEffect.Stop();
        }
    }

    void DestroyCar()
    {
        OnCarDestroyed?.Invoke();
        
        // Disable car controls
        if (carController != null)
        {
            carController.enabled = false;
        }
        
        // Play destruction effects
        if (smokeEffect != null)
        {
            smokeEffect.Play();
        }
        
        // Optionally spawn explosion or fire effects here
        
        // Disable rigidbody or make it kinematic
        if (carRigidbody != null)
        {
            carRigidbody.isKinematic = true;
        }
    }

    // Public methods
    public void RepairCar(float repairAmount)
    {
        currentHealth += repairAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        OnHealthChanged?.Invoke(currentHealth);
        
        // Remove some visual damage
        if (activeDamageObjects.Count > 0 && repairAmount > 20f)
        {
            GameObject damageToRemove = activeDamageObjects[activeDamageObjects.Count - 1];
            activeDamageObjects.RemoveAt(activeDamageObjects.Count - 1);
            Destroy(damageToRemove);
        }
        
        UpdateCarPerformance();
    }

    public void FullRepair()
    {
        currentHealth = maxHealth;
        engineDamaged = false;
        
        for (int i = 0; i < wheelsDamaged.Length; i++)
        {
            wheelsDamaged[i] = false;
        }
        
        for (int i = 0; i < lightsDamaged.Length; i++)
        {
            lightsDamaged[i] = false;
        }
        
        // Remove all visual damage
        foreach (GameObject damageObject in activeDamageObjects)
        {
            if (damageObject != null)
            {
                Destroy(damageObject);
            }
        }
        activeDamageObjects.Clear();
        
        // Restore original materials
        if (carBodyRenderer != null && damagedMaterials.Length > 0)
        {
            // Assuming first material is the original
            carBodyRenderer.material = damagedMaterials[0];
        }
        
        UpdateCarPerformance();
        OnHealthChanged?.Invoke(currentHealth);
    }

    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public bool IsEngineDestroyed()
    {
        return engineDamaged;
    }

    public bool IsWheelDamaged(int wheelIndex)
    {
        return wheelIndex >= 0 && wheelIndex < wheelsDamaged.Length && wheelsDamaged[wheelIndex];
    }
}

