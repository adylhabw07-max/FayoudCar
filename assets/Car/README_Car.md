# Car Readme

This folder contains car related scripts.

README_Car - Fayoud Car (Car module)
===================================

مكان الملفات:
Assets/Scripts/Car/

الملفات الأساسية:
- CarStats.cs         -> ScriptableObject لتعريف مواصفات كل سيارة
- AdvancedCarController.cs -> فيزيائيات السيارة (WheelColliders, torque, steering)
- EngineSoundAdvanced.cs   -> مزج صوتي متعدد طبقات مبني على RPM
- InteriorSwitch.cs        -> تبديل بين منظور المقصورة والخارجية، وتشغيل الأنوار
- CarCustomization.cs      -> تغيير لون السيارة باستخدام MaterialPropertyBlock
- InputHandler.cs          -> واجهة إدخال عامة (يدعم الكيبورد ويمتد لـ UI Buttons)
- SaveManager.cs           -> حفظ اختيار السيارة واللون عبر PlayerPrefs
- CarDatabase.cs           -> سجل السيارات (ScriptableObject)

خطوات سريعة لإعداد Prefab سيارة (بدون أخطاء):
1) استورد موديل FBX/GLB للسيارة وضعه داخل `Assets/Art/Cars/<Model>/`
2) قم بإنشاء Prefab جديد (مثلاً: Car_Maybach_SL) وضع الموديل داخله.
3) أنشئ child باسم WheelColliders وأضف 4 WheelCollider components مسماة FL, FR, RL, RR.
   - اضبط radius, suspension distance, spring, damper, forward/sideways friction curves.
4) أنشئ child باسم WheelMeshes وضع تحته الميشات المرئية للعجلات (meshFL, meshFR, ...)
5) ضع Rigidbody على root للـ prefab واضبط mass (حسب CarStats).
6) أضف مكون AdvancedCarController على الـ prefab وحدد wheel colliders وmesh transforms وCarStats asset.
7) أضف مكونات AudioSource loops وعددها 3-5 ثم عينهم في EngineSoundAdvanced.rpmLayers.
8) أضف CarCustomization وحدد bodyRenderers للمادة.
9) أنشئ Cameras (cockpitCamera, chaseCamera) في المشهد أو داخل prefab وربطها في InteriorSwitch.
10) قم بإنشاء CarDatabase asset عبر: Assets -> Create -> FayoudCar -> CarDatabase
    - أضف كل CarEntry واربط prefab + thumbnails + engine audio layers.
11) جرب Prefab في Scene بسيط: ضع Prefab، شغّل المشهد واضبط InputHandler values (في Editor استخدم لوحة المفاتيح).

نصائح مهمة:
- تأكد إن ملفات Audio loop نظيفة وبدون click عند بداية/نهاية loop.
- لتقليل استهلاك الذاكرة عند وجود أصوات كثيرة: اضبط Import Settings -> Load Type = Streaming أو Compressed.
- استخدم pooling للـ traffic بدلاً من Instantiate كثيف في اللعبة الحقيقية.
- لواقعية صوتية أقوى استخدم FMOD أو Wwise (integration لاحق).

لو عايز، أجهز لك الآن:
- Prefab مثال واحد (placeholder low-poly) + 3 ملفات صوتية تجريبية داخل ZIP لتجربتها مباشرة.
- أو أكمّل بكتابة ملفات Map/Traffic وملفات Sound manager (لو انت جاهز).