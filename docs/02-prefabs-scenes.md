# Шаг 2. Префабы и сборка сцен

Создайте папку `Assets/Prefabs`. Каждый объект ниже собирается на сцене,
затем перетаскивается в эту папку (становится префабом), а со сцены удаляется
(кроме случаев, где указано «остаётся на сцене»).

Все размеры в юнитах (1 юнит = 100 px).

---

## 2.1. GameManager (остаётся на каждой сцене)

1. Пустой объект `GameManager` (GameObject → Create Empty).
2. Повесьте скрипт `GameManager`. Настройки: Max Lives = 3, Fives Per Life = 10.
3. Сделайте префаб и **поместите его экземпляр в каждую из 8 сцен**.
   Дубликаты уничтожают сами себя (синглтон), зато любую сцену можно запускать
   напрямую из редактора для теста.

## 2.2. Игрок `Player`

1. GameObject → 2D Object → Sprites → **Square**, имя `Player`.
2. SpriteRenderer: Color = синий (например `#2255DD`). Scale = **(0.6, 0.8, 1)** — это 60×80 px.
3. **Tag = Player**.
4. Добавьте **Rigidbody2D**: Body Type = Dynamic, Gravity Scale = 1,
   Collision Detection = **Continuous** (чтобы не проскакивать сквозь платформы),
   Constraints → **Freeze Rotation Z**.
5. Добавьте **BoxCollider2D**.
6. Чтобы игрок не «прилипал» к стенам: Assets → Create → 2D → Physics Material 2D,
   имя `NoFriction`, Friction = 0, Bounciness = 0. Назначьте его в поле Material коллайдера игрока.
7. Повесьте `PlayerController`:
   - Move Speed = 6, Jump Force = 13 (при гравитации -30 высота прыжка ≈ 2.8 юнита);
   - **Ground Layer = Ground** (обязательно!);
   - остальное по умолчанию.
8. Сделайте префаб. На каждом уровне ставится один экземпляр в стартовой точке.

## 2.3. Платформы и земля

1. Square, имя `Platform`. Color = коричневый (`#8B5A2B`) или серый.
2. **Layer = Ground**. BoxCollider2D. Без Rigidbody2D (статичный объект).
3. Префаб. На уровне размер задаётся Scale: земля — например (10, 1, 1),
   маленькая платформа — (2, 0.5, 1). Коллайдер масштабируется вместе с объектом.

## 2.4. Препятствия

Общее: у всех — **Layer = Ground**, скрипт `Obstacle` (Deals Damage = вкл.),
**один BoxCollider2D на корневом объекте**, охватывающий всю фигуру
(дочерние спрайты — только визуал, без коллайдеров).

**Парта `Desk`** — пустой корень + 3 дочерних Square:
- столешница: Scale (1.4, 0.15), позиция (0, 0.55), цвет коричневый;
- две ножки: Scale (0.12, 0.55), позиции (-0.55, 0.27) и (0.55, 0.27), тот же цвет.
- BoxCollider2D на корне: Size (1.4, 0.7), Offset (0, 0.35).

**Скамейка `Bench`** — один Square: Scale (2.0, 0.3), цвет зелёный (`#2E8B57`).
BoxCollider2D по умолчанию (растянется от Scale).

**Стопка книг `Books`** — пустой корень + 3–4 Square друг на друге:
Scale каждой (0.7, 0.18), позиции по Y: 0.09, 0.27, 0.45…, цвета разные
(красный, синий, жёлтый). BoxCollider2D на корне: Size (0.7, 0.6), Offset (0, 0.3).

## 2.5. Враги

Общее: **Tag = Enemy**, скрипт `Enemy`, точки патруля задаются полями
Patrol Offset A/B (смещения от стартовой позиции; в редакторе виден жёлтый маршрут-гизмо).

**«Двойка» `EnemyDvoyka`** (аналог гумбы):
- Square, Scale (0.5, 0.5), Color = красный (`#CC2222`).
- Rigidbody2D: Dynamic, Freeze Rotation Z. BoxCollider2D.
- Enemy: Move Type = **Walk Patrol**, Move Speed = 2, Offset A = (-2, 0), B = (2, 0).

**«Формула» `EnemyFormula`** (летающая):
- Square, Scale (1.2, 0.35), Color = серый (`#888888`).
- Rigidbody2D: тип станет Kinematic автоматически (скрипт), но выставьте **Kinematic** сразу.
- BoxCollider2D.
- Enemy: Move Type = **Fly Patrol**, Move Speed = 2.5, Offset A = (-2.5, 0), B = (2.5, 0)
  (или вертикальный маршрут: A = (0, -1.5), B = (0, 1.5)).

**«НК» `EnemyNK`**:
- **Circle**, Scale (0.55, 0.55), Color = оранжевый (`#FF8C00`).
- Rigidbody2D Dynamic + Freeze Rotation Z, CircleCollider2D.
- Enemy: Walk Patrol, Move Speed = 3 (быстрее двойки).

## 2.6. Собираемые предметы

**«Пятёрка» `Five`**:
- **Circle**, Scale (0.4, 0.4), Color = жёлтый (`#FFD700`).
- CircleCollider2D, галочка **Is Trigger**.
- Скрипт `Collectable`, Type = **Five**.
- Необязательно: дочерний объект → 3D Object → Text (TextMesh), текст «5»,
  чёрный, Font Size 60, Character Size 0.1 — цифра на монетке.

**«Правильный ответ» `Answer`** (только арена босса):
- Square, Scale (0.5, 0.6), Color = зелёный (`#33CC55`).
- BoxCollider2D + Is Trigger. `Collectable`, Type = **Answer**.

## 2.7. Чекпоинт `Checkpoint`

1. Пустой корень + дочерние:
   - основание: Square, жёлтый, Scale (0.5, 0.5), позиция (0, 0.25);
   - палка: Square, серый, Scale (0.07, 1.2), позиция (0, 1.1);
   - флажок: 2D Object → Sprites → **Triangle**, жёлтый, Scale (0.4, 0.3),
     позиция (0.25, 1.55), Rotation Z = -90.
2. На корне: BoxCollider2D, **Is Trigger**, Size (0.6, 2), Offset (0, 1).
3. Скрипт `Checkpoint` (при активации весь флажок станет зелёным).

## 2.8. Зона смерти `DeathZone`

1. Пустой объект + BoxCollider2D, **Is Trigger**.
2. Скрипт `DeathZone`.
3. На уровне: растянуть по всей длине уровня (Scale X = 200) и разместить
   на 3–4 юнита **ниже** самой нижней платформы.

## 2.9. Снаряд босса `Projectile`

1. Square, Scale (0.6, 0.25), Color = тёмно-серый (`#555555`).
2. **Rigidbody2D: Kinematic** (обязательно — иначе триггер не сработает о статичную землю).
3. BoxCollider2D + **Is Trigger**. Скрипт `BossProjectile`.
4. Префаб (на сцене не размещается — его спавнит босс).

## 2.10. Босс `Boss`

1. Square, имя `Boss`, Scale **(1.5, 2.2)**, Color = красный (`#BB1111`). **Tag = Enemy**.
2. Дочерний TextMesh с буквой «P» (белая, крупная) — метка преподавателя.
3. Rigidbody2D: **Kinematic**. BoxCollider2D.
4. Дочерний пустой объект `FirePoint` на краю босса (позиция (-0.8, 0.5)).
5. Скрипт `BossController`:
   - Projectile Prefab = `Projectile`, Fire Point = `FirePoint`;
   - Shots Per Series = 4, Delay Between Shots = 1.2, Projectile Speed = 6;
   - Tired Duration = 4;
   - Answer Prefab = `Answer`;
   - Answer Spawn Points — см. сборку арены в `03-levels.md`;
   - Patrol Half Width = 2, Patrol Speed = 1.5.
6. Префаб. На уровнях меняйте только цвет/скорости для разнообразия
   (у боссов старших курсов Shots Per Series = 5–6, Delay = 0.9–1.0).

---

## 2.11. Canvas игрового уровня (HUD + управление + пауза)

> Используйте **UI → Legacy → Text** и **Legacy → Button**, НЕ TextMeshPro:
> стандартный шрифт TMP не содержит кириллицу. Шрифт легаси-текста (Arial) — содержит.

1. GameObject → UI → **Canvas** (EventSystem создастся автоматически — он обязателен для кнопок).
2. Canvas Scaler: UI Scale Mode = **Scale With Screen Size**,
   Reference Resolution = **1080×1920**, Match = 0.5.
3. Повесьте на Canvas скрипт `UIController`.

Внутри Canvas создайте:

**HUD (верх экрана):**
- `FivesText` (Legacy Text): якорь top-left, позиция (~40, -40 от угла), Font Size 48,
  белый, текст «Оценки: 0». Перетащите в поле Fives Text у UIController.
- `Hearts` — 3 UI Image (красные квадраты 50×50) в ряд, якорь top-left, под текстом.
  Перетащите все три в массив Heart Icons.
- `PauseButton` (Legacy Button): якорь top-right, 90×90, текст «II».
  OnClick → UIController.**Pause**.

**ControlsPanel (низ экрана)** — пустой объект-контейнер внутри Canvas, якорь stretch-bottom:
- `LeftButton`: Image 160×160, якорь bottom-left, позиция (40, 40), полупрозрачный серый, текст «←».
  Компонент **HoldButton**: On Pressed → UIController.**LeftPressed**, On Released → UIController.**LeftReleased**.
- `RightButton`: рядом, позиция (220, 40), текст «→».
  HoldButton: On Pressed → **RightPressed**, On Released → **RightReleased**.
- `JumpButton`: якорь bottom-right, позиция (-40, 40), 180×180, текст «↑».
  HoldButton: On Pressed → UIController.**JumpPressed** (On Released можно не назначать).
- Контейнер перетащите в поле Controls Panel у UIController.

**PausePanel** (по умолчанию выключен, поле Pause Panel у UIController):
- полупрозрачный чёрный Image на весь экран;
- заголовок «Пауза» + 3 Legacy Button по центру:
  «Продолжить» → UIController.**Resume**, «Заново» → UIController.**RestartLevel**,
  «В меню» → UIController.**ToMainMenu**.

Соберите Canvas один раз, сделайте префаб `GameUI` и ставьте на каждый уровень.

---

## 2.12. Сцены-меню

На каждой: Canvas (та же настройка Scaler) + EventSystem + объект с `MenuController`
(+ экземпляр префаба GameManager). В поле Game Manager Prefab у MenuController
перетащите префаб GameManager.

| Сцена | Элементы | Кнопки → методы MenuController |
|---|---|---|
| `MainMenu` | Заголовок «ЭКЗАМЕНЫ» (Font Size 120) | «Играть» → **Play**; «Продолжить» → **Continue** (кнопку перетащить в поле Continue Button — она сама скроется, если сохранённого прогресса нет) |
| `GameOver` | Текст «Не сдал!» | «Повторить уровень» → **RetryLevel**, «В главное меню» → **ToMainMenu** |
| `Victory` | Text `VictoryText` (заполнится сам: «[Курс] сдан!») — перетащить в поле Victory Text | «Далее» → **NextLevel** |
| `FinalDiploma` | «Поздравляем, вы получили диплом!» | «Играть снова» → **ToMainMenu** |

---

## 2.13. Сборка игрового уровня (чеклист)

1. Экземпляры: `GameManager`, `Player` (стартовая точка), `GameUI`, Main Camera с `CameraFollow`
   (задать Min/Max X/Y — границы уровня), `DeathZone` под уровнем.
2. Платформы, препятствия, враги, пятёрки, чекпоинты — по схеме из `03-levels.md`.
3. Арена босса в конце + сам босс + точки спавна ответов.
4. Проверка в редакторе: стрелки — бег, пробел — прыжок; мышью можно жать экранные кнопки.
