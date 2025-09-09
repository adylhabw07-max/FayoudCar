README - CarAdvanced (Fayoud Car)
=================================

1) متطلبات المشروع:
   - Unity 2021.3 LTS أو أحدث (موصى به 2022.3 LTS).
   - URP (Recommended) أو Built-in pipeline.
   - (اختياري) FMOD for Unity لتجربة صوتية أفضل. (https://www.fmod.com/unity) 2

2) إضافة الملفات:
   - ضع السكربتات داخل Assets/Scripts/CarAdvanced
   - ضع RoadImporterEditor.cs داخل Assets/Editor
   - ضع sample CSV في Assets/Data

3) تجهيز Car Prefab (خطوات محورية):
   a) استورد موديل السيارة (FBX/GLB) بجودة عالية؛ أنشئ Prefab باسم Car_<Model>.
   b) داخل الـ Prefab: أنشئ child "WheelColliders" وضع 4 WheelCollider components مسماة FL, FR, RL, RR.
   c) أنشئ child "WheelMeshes" لروابط الميش المرئية.
   d) ضع Rigidbody على root واجعل Mass مطابق للإحصائيات.
   e) اسحب ولفّ السكربت AdvancedCarController إلى prefab، عين WheelColliders وWheelMeshes، اضبط القيم (mass, torque...).
   f) أضف AudioSource components متسلسلة ثم اسحبها إلى array rpmLayers في EngineSoundAdvanced.
   g) أنشئ Cameras: cockpitCamera و chaseCamera وأضف InteriorSwitch لتمكين التبديل.

4) إضافة Road / Traffic:
   - عدّل CSV إلى إحداثيات عالمية أو استخدم Mapbox/OpenStreetMap لتحويل GPS إلى Unity coords.
   - Tools -> FayoudCar -> Import Road Waypoints (CSV) لإنشاء GameObject به LineRenderer وWaypoints.
   - اربط نقاط spawn لمولد TrafficSpawner.

5) الصوت:
   - للحصول على صوت محرك واقعي جداً: استخدم حزم صوت احترافية (مثال: "Realistic Engine Sounds 2" من Skril Studio). 3
   - أو استخدم FMOD للمزج الديناميكي ثم ربط FMOD events بمحدد RPM.

6) مصادر النماذج وملفات الصوت (موصى بها):
   - موديلات مرسيدس عالية الجودة: Sketchfab / TurboSquid / CGTrader. 4
   - Mapbox SDK لاستيراد خرائط حقيقية والتعامل مع إحداثيات: https://www.mapbox.com/unity/ . 5

7) نصائح لتجنب الأخطاء:
   - ضع ملفات Editor في مجلد Editor.
   - تحقق من إعداد Fixed Timestep (Project Settings -> Time) على 0.02.
   - استخدم AudioClip import settings: Load Type = Streaming لملفات صوت طويلة.
   - لا ترفع ملفات .meta أو Assets ضخمة إلى repo قبل اختبار الأداء.

8) الخطوة التالية:
   - إذا تريد: أجهز لك Prefab مثال لمرسيدس (placeholder: low-poly) + ملفات صوتية تجريبية (loops قصيرة) في ZIP لتجربتها محلياً.