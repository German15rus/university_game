# Шаг 4. Сборка WebGL-билда

## 4.1. Player Settings

**File → Build Settings → Player Settings** (платформа WebGL уже выбрана на шаге 1).

**Resolution and Presentation:**
- WebGL Template: **Minimal** (меньше лишнего в HTML; можно Default, если нужен прогресс-бар).
- Default Canvas Width = **1080**, Default Canvas Height = **1920**.
- Run In Background: вкл.

> В WebGL нет настройки «Orientation Portrait» как на iOS/Android — ориентацию
> контролирует страница. Игра просто рендерится в вертикальный canvas 1080×1920,
> а страница подгоняет его под экран (CSS ниже, п. 4.4).

**Other Settings:**
- Color Space: Gamma (быстрее для WebGL).
- Api Compatibility Level: **.NET Standard 2.1**.
- **Managed Stripping Level: High** — вырезает неиспользуемый код, заметно уменьшает билд.
- Strip Engine Code: вкл.

**Publishing Settings:**
- **Compression Format: Brotli** — лучший размер (требует HTTPS-хостинг).
  Если хостинг простой/без настройки заголовков — выберите **Gzip** + включите
  **Decompression Fallback** (билд чуть больше, зато работает где угодно).
- Data Caching: вкл. (повторные загрузки быстрее).

**Quality (Project Settings → Quality):** для WebGL оставьте один уровень (Medium),
Anti Aliasing = Disabled или 2x — для квадратов больше не нужно.

## 4.2. Оптимизация размера

- Build Settings → **Code Optimization: Disk Size with LTO** (2022.3 поддерживает).
- Player → Other Settings → **Enable Exceptions: None** (мы не полагаемся на try/catch).
- Не тащите в проект лишние пакеты: Window → Package Manager → удалите
  Visual Scripting, Timeline, Cinemachine и прочее, что не используется.
- Спрайты-примитивы и отсутствие звука уже дают минимальный размер —
  итоговый билд MVP обычно 3–6 МБ (Brotli).

## 4.3. Сборка

1. File → Build Settings → проверьте список сцен (MainMenu — index 0).
2. **Build** → выберите пустую папку, например `Build/`.
3. Получите: `index.html`, папки `Build/` и `TemplateData/`.

> Открыть `index.html` двойным кликом НЕ получится — браузер блокирует загрузку
> по file://. Запускайте через локальный сервер:
> - Unity: Build And Run — поднимет сервер сам;
> - или в папке билда: `python -m http.server 8000` → http://localhost:8000.

## 4.4. Встраивание в HTML (портрет на мобильном)

Замените содержимое `index.html` (шаблон Minimal) на адаптивный вариант —
canvas растягивается на весь экран, сохраняя пропорцию 9:16:

```html
<!DOCTYPE html>
<html lang="ru">
<head>
  <meta charset="utf-8">
  <meta name="viewport"
        content="width=device-width, initial-scale=1.0, user-scalable=no, viewport-fit=cover">
  <title>Экзамены</title>
  <style>
    html, body { margin: 0; padding: 0; background: #111; height: 100%; overflow: hidden; }
    #wrap {
      display: flex; justify-content: center; align-items: center;
      width: 100vw; height: 100vh;
    }
    /* canvas держит пропорцию 9:16 и вписывается в экран */
    #unity-canvas {
      width: min(100vw, calc(100vh * 9 / 16));
      height: min(100vh, calc(100vw * 16 / 9));
      background: #000;
    }
    /* подсказка при горизонтальной ориентации телефона */
    #rotate { display: none; position: fixed; inset: 0; background: #111; color: #fff;
      z-index: 10; justify-content: center; align-items: center; font: 24px sans-serif; }
    @media (orientation: landscape) and (max-height: 500px) {
      #rotate { display: flex; }
    }
  </style>
</head>
<body>
  <div id="rotate">Поверните телефон вертикально 📱</div>
  <div id="wrap"><canvas id="unity-canvas" tabindex="-1"></canvas></div>

  <script src="Build/BUILDNAME.loader.js"></script>
  <script>
    createUnityInstance(document.querySelector("#unity-canvas"), {
      dataUrl: "Build/BUILDNAME.data.br",
      frameworkUrl: "Build/BUILDNAME.framework.js.br",
      codeUrl: "Build/BUILDNAME.wasm.br",
      companyName: "Student",
      productName: "Ekzameny",
      productVersion: "1.0",
      // важно для мобильных: рендерим в разрешении CSS-размера, а не девайса,
      // иначе на телефонах с DPR=3 просядет FPS
      devicePixelRatio: 1
    });
  </script>
</body>
</html>
```

Замените `BUILDNAME` на реальное имя файлов из папки `Build/`
(обычно совпадает с именем папки билда). Если собирали с Gzip —
расширения будут `.gz`, с Decompression Fallback — без суффикса вовсе.

## 4.5. Хостинг

- **itch.io** — проще всего: zip папки билда (index.html в корне архива) →
  загрузить как HTML-игру → включить «Mobile friendly». Brotli поддерживается.
- **GitHub Pages / Netlify**: для Brotli нужен заголовок `Content-Encoding: br`
  для файлов `.br` — на GitHub Pages его нет, поэтому там собирайте с
  **Gzip + Decompression Fallback**.

## 4.6. Чек-лист перед публикацией

- [ ] Все 8 сцен в Build Settings, MainMenu первая.
- [ ] Игра тестировалась в Game-окне 1080×1920 (портрет).
- [ ] Экранные кнопки нажимаются на телефоне (проверить тачем, не только мышью).
- [ ] После Game Over и Victory сцены загружаются корректно.
- [ ] После 4-го босса открывается FinalDiploma.
