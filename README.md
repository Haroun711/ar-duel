# AR Duel — لعبة تصويب بالواقع المعزز على شبكة واحدة

لعبة شوتر بسيطة بالواقع المعزز: كاميرا الموبايل هي الشاشة، والسلاح في ركن الشاشة،
بتصوّر ناس حقيقيين في نفس الأوضة، وبتشوف خصمك على شكل مجسّم واقف في مكانه الحقيقي.
من 1 لـ 4 لاعبين في كل فريق، وكل اللاعبين على نفس الراوتر.

المشروع مرفوع على GitHub وبيتبني في السحابة، مش محتاج Unity ولا أي برنامج على جهازك.

## تنزيل الـ APK

آخر نسخة جاهزة: صفحة **Releases** في المستودع.

1. نزّل `ARDuel.apk` على الموبايل.
2. افتح الملف، ولو ظهر تحذير اختار **السماح بالتثبيت من هذا المصدر**.
3. لازم يكون على الجهاز **Google Play Services for AR** (ARCore). معظم الأجهزة الحديثة
   فيها، ولو مش موجود نزّله من Play Store.
4. افتح اللعبة، وجّه الموبايل على الأرض واضغط عشان تحدد نقطة البداية.

## إزاي تطلع نسخة جديدة

أي تعديل على الكود يتدفع على فرع `main`، والبناء بيشتغل لوحده، والـ APK بيظهر في تبويب
**Actions** (وبعدين في Releases لو عملت إصدار).

الأسرار المطلوبة في المستودع (`Settings > Secrets and variables > Actions`):
`UNITY_EMAIL` و `UNITY_PASSWORD`. مفيش ملف ترخيص (.ulf) مطلوب: البناء بيفعّل الترخيص
الشخصي جوّه نفس الكونتينر اللي بيبني، باستخدام الـ licensing client اللي جاي مع المحرر.

---

## الآيفون — الحقيقة كاملة

الكود واحد للاتنين، بس آيفون مختلف:

- الـ workflow بتاع iOS بينتج **مشروع Xcode**، مش تطبيق جاهز.
- عشان تحوّله لتطبيق على آيفون محتاج: **جهاز ماك** + **Xcode** + **حساب Apple
  Developer** (99 دولار في السنة) للتوزيع، أو حساب مجاني لو هتجربه على جهازك
  لمدة 7 أيام بس.
- من غير ماك، مفيش طريقة تعمل build لآيفون. دي قاعدة من Apple مش مننا.

الخطة العملية: ابدأ بأندرويد دلوقتي، ولما توصل لمرحلة الآيفون ابعتلي وأنا أجهزلك
خطوات الـ Xcode.

---

## إيه اللي موجود في المشروع

```
ARDuel/
├─ Assets/
│  ├─ Editor/                 سكربتات بتشتغل في المحرر بس
│  │  ├─ ProjectBootstrap.cs  بيولّد المشهد والـ prefabs وإعدادات المشروع
│  │  └─ CIBuild.cs           الدالة اللي السحابة بتنادي عليها للبناء
│  ├─ Resources/Weapons/      الأسلحة كـ ScriptableObject (عدّل الأرقام من هنا)
│  ├─ Scenes/                 المشهد بيتولّد وقت البناء (فاضي في الريبو)
│  └─ Scripts/
│     ├─ AR/                  تثبيت نقطة الأصل المشتركة
│     ├─ Bootstrap/           نقطة البداية + بناء الكاميرا والمواد
│     ├─ Core/                القواعد، نقطة الأصل، قراءة اللمس
│     ├─ Gameplay/            صناديق الستر (cover)
│     ├─ Net/                 الشبكة المحلية، اللاعب، الجولة
│     ├─ Player/              مجسّم الخصم + السلاح في ركن الشاشة
│     └─ UI/                  اللوبي والـ HUD
├─ Packages/manifest.json     نسخ الباكدجات (AR Foundation, Netcode, URP)
├─ ProjectSettings/           نسخة Unity
└─ .github/workflows/         ملفات البناء في السحابة
```

**ليه مفيش مشهد (scene) جاهز؟** لأن المشهد والـ prefabs مش ممكن يتكتبوا بإيد من غير
Unity. فسكربت `ProjectBootstrap` بيولّدهم وقت البناء في السحابة. لو نزّلت Unity بعد
كده، هتلاقي في القايمة **AR Duel → Rebuild project assets** بيولّدهم عندك.

---

## إزاي تعدّل اللعبة

- **أرقام الأسلحة:** افتح `Assets/Resources/Weapons/Rifle.asset` بأي محرر نصوص
  وغيّر `damage` أو `roundsPerMinute` أو `magazineSize`. الأرقام دي بتتقري زي ما هي.
- **الصحة والرجوع:** `Assets/Scripts/Core/GameRules.cs` (كل اللاعبين 100 صحة،
  الرجوع 9 في الثانية بعد 4 ثواني من غير إصابة، وده بيحصل جوه الستر بس).
- **الشبكة والمنفذ:** نفس الملف، `DefaultPort = 7777`.
- **بعد أي تعديل:** اعمل commit، والبناء بيبدأ لوحده.

---

## حالة البناء

المشروع بيتبني لوحده على GitHub Actions وطلع APK فعلاً (إصدار v0.1.0 في صفحة Releases).
أول بناء اتصلح فيه:
- تعارض الاسم `NetworkPlayer` مع `UnityEngine.NetworkPlayer` (اتحل بـ alias).
- `NetworkConfig.Prefabs` في Netcode 1.9 بياخد `NetworkManager.AddNetworkPrefab`.
- XR Plug-in Management مكانش متظبط، فالـ ARCore loader مكانش داخل البناء (اتصلح بتكوين `XRGeneralSettingsPerBuildTarget` و`AssignLoader`).
- ARCore بيرفض Vulkan، فالأندرويد على OpenGL ES 3 بس.
- ARPlaneManager كان ناقص، فمكانش هيعرف يحدد الأرض.

لو البناء فشل بعد تعديلك: افتح تبويب Actions، افتح الـ run، ونزّل الـ artifact اللي اسمه
`unity-log` — فيه رسالة الخطأ الحقيقية.

## English summary

### Implemented

- Unity 2022.3 LTS project (URP + AR Foundation 5.1 with the ARCore and ARKit plugins),
  one codebase for Android and iPhone.
- Local-network multiplayer with Netcode for GameObjects over Unity Transport:
  host/client on a UDP port, no relay, no internet service, no account.
- Shared origin instead of Cloud Anchors: every phone taps the same marked floor spot,
  and all gameplay positions travel as coordinates relative to that origin.
- Hitscan shooting from the camera through the crosshair. The host is authoritative:
  it re-raycasts the shot, applies damage, checks fire rate and magazine size.
- Identical health for everyone (100), gradual regeneration only while behind cover,
  where "behind cover" is a server-side line-of-sight check against the cover crates.
- Three weapons (Pistol, Rifle, Marksman) as ScriptableObjects in
  `Assets/Resources/Weapons`, tunable without touching code.
- Lobby: host or join by LAN address, team switching (max 4 per team), ready state,
  weapon picker, round start, score to 25 or 5 minutes.
- Death/respawn, kill feed counters, hit marker, HUD with health, ammo, score, timer.

### Simplified on purpose

- **Alignment is approximate.** Two phones have independent AR tracking frames. Placing
  the origin on the same spot with the same facing direction makes positions roughly
  agree, but yaw error and tracking drift grow with distance and time. Expect avatars
  to sit a little off from the real person, more so far from the origin. A marker-based
  fix (AR Tracked Image as the shared frame) is the v2 path.
- **Players are never teleported.** Your position is your real position; respawning
  happens where you stand.
- **Cover is virtual.** Six crates are spawned at fixed origin-relative positions on
  every phone. Real furniture is not detected.
- **No Bluetooth.** Discovery is "read the address from the host screen and type it".
- **No prediction or interpolation smoothing.** Remote avatars move at 15 Hz updates
  and will look slightly steppy on a busy Wi-Fi.
- **UI text is English.** Arabic in Unity's legacy UI needs a font with Arabic glyphs
  plus right-to-left shaping, which is a separate piece of work.

### Fixed during the first cloud builds
Ambiguous `NetworkPlayer` vs `UnityEngine.NetworkPlayer` (aliased), `NetworkConfig.Prefabs`
in Netcode 1.9 (`NetworkManager.AddNetworkPrefab`), the missing XR Plug-in Management
settings asset (created and the ARCore/ARKit loaders assigned in `ProjectBootstrap`),
Vulkan being rejected by ARCore (Android now builds OpenGL ES 3 only), and the missing
`ARPlaneManager` that floor placement depends on.

### Not verified
The game has never been run on a physical phone. The build, the manifest (ARCore feature,
camera permission) and the XR loader line in the build log are checked; gameplay is not.
