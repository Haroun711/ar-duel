# AR Duel — لعبة تصويب بالواقع المعزز على شبكة واحدة

لعبة شوتر بسيطة بالواقع المعزز: كاميرا الموبايل هي الشاشة، والسلاح في ركن الشاشة،
بتصوّر ناس حقيقيين في نفس الأوضة، وبتشوف خصمك على شكل مجسّم واقف في مكانه الحقيقي.
من 1 لـ 4 لاعبين في كل فريق، وكل اللاعبين على نفس الراوتر.

المشروع كامل هنا، والـ APK بيتبني في السحابة على GitHub — يعني مش محتاج تنزّل Unity
ولا أي برنامج على الكمبيوتر بتاعك.

---

## اللي محتاجه قبل ما تبدأ

| المحتاج | ليه | بفلوس؟ |
| --- | --- | --- |
| حساب GitHub | الكود والبناء في السحابة | مجاني |
| حساب Unity | الترخيص المجاني (Unity Personal) | مجاني |
| موبايل أندرويد واحد على الأقل | تشغيل اللعبة | — |
| نفس الراوتر لكل الموبايلات | اللعب المحلي | — |

مهم: خلي المستودع (repo) **عام / Public**. الحسابات المجانية في GitHub بتدي دقايق
بناء غير محدودة للمستودعات العامة، أما الخاصة فبتدي 2000 دقيقة في الشهر فقط،
والبناء الواحد بياخد من 30 لـ 60 دقيقة.

---

## الخطوة 1 — حساب GitHub

1. افتح `https://github.com` من المتصفح.
2. دوس **Sign up** (الزرار فوق على اليمين).
3. اكتب إيميلك، وباسورد، واسم مستخدم (بالإنجليزي، من غير مسافات).
4. هيتعملك إيميل فيه كود تأكيد — اكتبه في الصفحة اللي هتفتح.
5. لو سألك عن الخطة، اختار **Free**.

---

## الخطوة 2 — إنشاء المستودع (repo)

1. بعد ما تدخل، هتلاقي فوق على اليمين علامة **+** جنب صورتك. دوس عليها واختار **New repository**.
2. في **Repository name** اكتب: `ar-duel`
3. اختار **Public**.
4. سيب كل الاختيارات التانية زي ما هي (ما تعلمش على "Add a README file").
5. دوس الزرار الأخضر **Create repository**.

هتفتح صفحة فاضية فيها عنوان **Quick setup**. دي صفحة المستودع بتاعك.

---

## الخطوة 3 — رفع المشروع

فك ضغط ملف `ARDuel.zip` على الكمبيوتر. هتلاقي جوّاه مجلد اسمه `ARDuel` فيه
`Assets` و `Packages` و `ProjectSettings` ومجلد مخفي اسمه `.github`.

**الطريقة الأسهل (من غير أي برنامج):**

1. في صفحة المستودع الفاضية، دوس على الرابط اللي مكتوب عليه **uploading an existing file**.
2. افتح مجلد `ARDuel` على الكمبيوتر، وحدد **اللي جوّاه** (مش المجلد نفسه): `Assets`،
   `Packages`، `ProjectSettings`، `.github`، `README.md`، `.gitignore`.
   - لو مجلد `.github` مش ظاهر: في ويندوز من `View` فعّل **Hidden items**.
3. اسحبهم كلهم وارميهم في الصندوق اللي في نص الصفحة.
4. استنى لحد ما الأسماء تظهر كلها في القايمة.
5. تحت، في **Commit changes**، سيب الرسالة زي ما هي ودوس **Commit changes**.

**مهم:** لازم تتأكد إن مجلد `.github` اترفع. بعد الرفع، في صفحة المستودع هتلاقي
تاب اسمه **Actions** فوق. لو مش لاقيه أو لاقي رسالة إن مفيش workflows، يبقى المجلد
ما اترفعش — ارفعه لوحده بنفس الطريقة (اسحب مجلد `.github` كامل).

---

## الخطوة 4 — حساب Unity مجاني

1. افتح `https://id.unity.com` ودوس **Create a Unity ID**.
2. اكتب إيميل وباسورد، ووافق على الشروط.
3. فعّل الإيميل من الرسالة اللي هتوصلك.
4. من صفحة حسابك، لو سألك عن الخطة اختار **Unity Personal** (مجاني، طول ما دخلك
   أقل من 200 ألف دولار في السنة).

اكتب الإيميل والباسورد بتوع Unity في مكان آمن — هتحتاجهم في الخطوة الجاية.

> ملاحظة على الباسورد: GitHub Actions بيعمل مشاكل مع الباسورد اللي فيه رموز خاصة.
> الأحسن تخلي باسورد Unity حروف وأرقام إنجليزي بس.

---

## الخطوة 5 — الترخيص (license) وإضافته كـ Secret

Unity مش بيبني من غير ترخيص. عندك طريقين:

### الطريق (أ) — الأسهل والأضمن: Unity Hub مرة واحدة

مش محتاج تنزّل Unity نفسه (اللي حجمه جيجابايت). محتاج **Unity Hub** بس، برنامج صغير:

1. نزّل Unity Hub من `https://unity.com/download` وسطّبه على أي كمبيوتر ويندوز أو ماك.
2. افتحه، ودوس **Sign in** وادخل بحساب Unity بتاعك.
3. من فوق على الشمال دوس على أيقونة الترس (Settings) → تاب **Licenses**.
4. دوس **Add** → **Get a free personal license** → **Agree**.
5. الملف بيتحفظ في المسار ده:
   - ويندوز: `C:\ProgramData\Unity\Unity_lic.ulf`
   - ماك: `/Library/Application Support/Unity/Unity_lic.ulf`
   - لينكس: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
6. افتح الملف ده بأي محرر نصوص (Notepad)، واعمل تحديد للكل و**نسخ**.
7. بعد ما تخلص، اعمل **Sign out** من Unity Hub (ده بيرجّع الترخيص ومش بيخليه محجوز
   على جهازك، وبيخلي البناء في السحابة يشتغل من غير مشاكل).

### الطريق (ب) — من غير ما تنزّل أي حاجة

سيب `UNITY_LICENSE` فاضي، وحط بس الإيميل والباسورد. نسخة GameCI الحديثة بتحاول
تسجل دخول بحسابك لو الترخيص مش موجود. ده بيشتغل مع ناس كتير، لكن **مش مضمون**:
لو حسابك فيه تحقق بخطوتين (2FA) أو Unity غيّر الطريقة، البناء هيفشل.

**الخلاصة:** جرّب (ب) الأول، ولو فشل اعمل (أ) — وهو الطريق الرسمي.

### إضافة الأسرار (Secrets) على GitHub

1. في صفحة المستودع، دوس **Settings** (فوق، جنب الكلمة Code).
2. من القايمة الشمال: **Secrets and variables** → **Actions**.
3. دوس الزرار الأخضر **New repository secret**.
4. اعمل التلاتة دول واحد ورا التاني:

| الاسم (بالظبط) | القيمة |
| --- | --- |
| `UNITY_LICENSE` | محتوى ملف `Unity_lic.ulf` كله (لو مشيت على الطريق أ) |
| `UNITY_EMAIL` | إيميل حساب Unity |
| `UNITY_PASSWORD` | باسورد حساب Unity |

الاسم لازم يتكتب بالحرف الكبير زي ما هو، من غير مسافات.

---

## الخطوة 6 — التأكد إن الترخيص شغال

قبل ما تبني اللعبة، اتأكد إن الترخيص مقبول:

1. دوس تاب **Actions** فوق في صفحة المستودع.
2. من القايمة الشمال دوس **Unity license**.
3. على اليمين دوس **Run workflow** → سيب الاختيار `license-check` → دوس الزرار الأخضر
   **Run workflow**.
4. استنى 3–10 دقايق. لو العلامة بقت خضراء ✔ يبقى الترخيص تمام.
5. لو بقت حمراء ✖، افتح الـ job واقرا آخر سطور: أشهر سبب هو باسورد غلط أو حساب
   محتاج تأكيد.

---

## الخطوة 7 — بناء الـ APK

1. تاب **Actions** → من الشمال **Build Android APK**.
2. على اليمين **Run workflow** → **Run workflow**.
3. هتلاقي صف جديد بيتحرك. أول بناء بياخد من 30 لـ 60 دقيقة (بيحمّل Unity وينزّل
   الباكدجات). البناء اللي بعده أسرع بكتير بفضل الكاش.
4. لما يخلص بعلامة خضراء، افتح الصف، وفي آخر الصفحة هتلاقي قسم **Artifacts** فيه
   ملف اسمه **ARDuel-APK** — دوس عليه ينزل ملف مضغوط فيه `ARDuel.apk`.

> لو الـ workflow بقى أحمر: افتح الخطوة اللي اسمها **Build with Unity** واقرا آخر
> 30 سطر. الكود ده اتكتب من غير ما يتجرب على Unity، فأول بناء جايز يطلع أخطاء
> بسيطة — شوف قسم "أخطاء متوقعة" تحت.

---

## الخطوة 8 — تثبيت الـ APK على الموبايل

1. فك ضغط ملف `ARDuel-APK.zip` وهتلاقي `ARDuel.apk`.
2. ابعت الملف للموبايل (كابل، أو Google Drive، أو تليجرام لنفسك).
3. افتح الملف من الموبايل. أول مرة أندرويد هيقول **"For your security, your phone
   is not allowed to install unknown apps from this source"** — دوس **Settings**،
   وفعّل **Allow from this source**، وارجع دوس **Install**.
4. لو ظهر **Play Protect** بيحذّرك، دوس **Install anyway** (اللعبة مش موقّعة بمفتاح
   مطوّر، وده طبيعي).
5. افتح اللعبة، ووافق على إذن الكاميرا.

---

## الخطوة 9 — اللعب

كل الموبايلات لازم تكون على **نفس شبكة الواي فاي** (نفس الراوتر، ومش شبكة "Guest").

1. **أول حاجة:** كل لاعب يوجّه الموبايل ناحية الأرض، ويفضل واقف في نفس المكان
   وباصص في نفس الاتجاه، ويستنى لغاية ما تظهر دايرة صفراء على الأرض، وبعدين يدوس
   على الشاشة. كل اللاعبين لازم يدوسوا على **نفس النقطة** على الأرض.
2. **الهوست:** واحد يدوس **HOST A GAME**. هيكتب له البرنامج عنوان زي
   `192.168.1.20 : 7777` — يبعته لباقي اللاعبين.
3. **الباقي:** يكتبوا العنوان في الخانة ويدوسوا **JOIN A GAME**.
4. في اللوبي كل واحد يختار فريقه (**TEAM**) وسلاحه (**GUN**) وبعدين **READY**.
5. الهوست يدوس **START ROUND**.
6. التصويب: حط علامة النص (+) على الخصم ودوس على الشاشة (أو اسحب لو السلاح أوتوماتيك).
   لو خصمك واقف ورا صندوق ومش شايفه، هتلاقي مكتوب **IN COVER - REGENERATING**
   وصحته بترجع لوحدها.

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

## أخطاء متوقعة في أول بناء

الكود ده اتكتب واتقرا كويس، بس **ما اتجربش على Unity فعليًا**. الأماكن اللي جايز
تحتاج تعديل في أول بناء:

1. **إصدار الباكدجات:** لو Unity قال إن نسخة `com.unity.xr.arfoundation 5.1.5` مش
   موجودة، غيّرها في `Packages/manifest.json` لنسخة تانية من 5.1.x.
2. **تفعيل ARCore:** السكربت بيحاول يفعّل ARCore وARKit أوتوماتيك. لو فشل، الـ APK
   هيتعمل بس الكاميرا مش هتشتغل — الحل: نزّل Unity مرة واحدة، افتح
   **Edit → Project Settings → XR Plug-in Management** وعلّم على **ARCore**
   (وأندرويد) و**ARKit** (آيفون)، واعمل commit للتغيير.
3. **اسم الدالة في الـ workflow:** لو غيرت اسم `CIBuild.BuildAndroid`، لازم تغيّره
   في `.github/workflows/build-android.yml` كمان.
4. **إصدار Unity:** مثبت على `2022.3.62f2` في `ProjectSettings/ProjectVersion.txt`.
   لو عايز تغيّره، غيّره من الملف ده بس.

---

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

### Most likely to need fixing on the first compile

- `ProjectBootstrap.ConfigureXrLoaders` and `ConfigureRenderPipeline` reach the XR
  Management and URP APIs through reflection. If a name differs in this package
  version, you get a warning in the log and no AR (or the built-in pipeline) instead
  of a compile error. Check the build log for `[ARDuel]` lines.
- Netcode for GameObjects 1.9.1 + Unity Transport 1.4.0 are pinned; newer versions
  change the transport connection API.
- Prefabs and the scene are generated by an editor script at build time. If
  `Resources/PlayerAvatar.prefab` fails to generate, the log says so and the game will
  not spawn players.
- The `.asset` weapon files are hand-written YAML with a pinned script GUID. If Unity
  reimports them with a different GUID, `WeaponLibrary` falls back to the same numbers
  in code, so the game still runs.
