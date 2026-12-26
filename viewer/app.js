const lessons = [
  { id: "lesson-01", title: "01 Runtime", path: "../lessons/lesson-01/README.md", dotnet: "../labs/lab-01-runtime/dotnet/README.md", python: "../labs/lab-01-runtime/python/README.md" },
  { id: "lesson-02", title: "02 Types and memory", path: "../lessons/lesson-02/README.md", dotnet: "../labs/lab-01-runtime/dotnet/README.md", python: "../labs/lab-01-runtime/python/README.md" },
  { id: "lesson-03", title: "03 GC and disposal", path: "../lessons/lesson-03/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" },
  { id: "lesson-04", title: "04 OOP and SOLID", path: "../lessons/lesson-04/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" },
  { id: "lesson-05", title: "05 Events and LINQ", path: "../lessons/lesson-05/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" },
  { id: "lesson-06", title: "06 Collections and errors", path: "../lessons/lesson-06/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" },
  { id: "lesson-07", title: "07 Async and reflection", path: "../lessons/lesson-07/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" },
  { id: "lab-02", title: "Lab 02 Order processing", path: "../labs/order-processing/README.md", dotnet: "../labs/order-processing/dotnet/README.md", python: "../labs/order-processing/python/README.md" }
];

const storageKey = "idcoder.learnpath.language";
let currentLesson = lessons[0];
let currentLang = localStorage.getItem(storageKey) || "dotnet";

function escapeHtml(value) {
  return value.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;");
}

function renderMarkdown(markdown) {
  const escaped = escapeHtml(markdown);
  const withCode = escaped.replace(/```([\s\S]*?)```/g, (_, code) => {
    const cleaned = code.replace(/^[a-zA-Z0-9_-]*\r?\n/, "");
    return `<pre><button class="copy" type="button">Copy</button><code>${cleaned}</code></pre>`;
  });
  return withCode
    .replace(/^### (.*)$/gm, "<h3>$1</h3>")
    .replace(/^## (.*)$/gm, "<h2>$1</h2>")
    .replace(/^# (.*)$/gm, "<h1>$1</h1>")
    .replace(/`([^`]+)`/g, "<code>$1</code>")
    .replace(/\n\n/g, "</p><p>");
}

async function loadText(path) {
  const response = await fetch(path);
  if (!response.ok) {
    throw new Error(`Could not load ${path}`);
  }
  return response.text();
}

function setTabs() {
  for (const button of document.querySelectorAll(".tab")) {
    const selected = button.dataset.lang === currentLang;
    button.setAttribute("aria-selected", selected ? "true" : "false");
  }
}

async function render() {
  setTabs();
  const lessonBody = document.getElementById("lesson-body");
  const languageBody = document.getElementById("language-body");
  lessonBody.innerHTML = `<p>${renderMarkdown(await loadText(currentLesson.path))}</p>`;
  const languagePath = currentLang === "python" ? currentLesson.python : currentLesson.dotnet;
  languageBody.innerHTML = `<p>${renderMarkdown(await loadText(languagePath))}</p>`;
  for (const button of document.querySelectorAll(".copy")) {
    button.addEventListener("click", async () => {
      const code = button.parentElement.querySelector("code").innerText;
      await navigator.clipboard.writeText(code);
      button.textContent = "Copied";
    });
  }
}

function boot() {
  const nav = document.getElementById("lesson-nav");
  for (const lesson of lessons) {
    const button = document.createElement("button");
    button.type = "button";
    button.textContent = lesson.title;
    button.addEventListener("click", async () => {
      currentLesson = lesson;
      await render();
    });
    nav.appendChild(button);
  }
  for (const button of document.querySelectorAll(".tab")) {
    button.addEventListener("click", async () => {
      currentLang = button.dataset.lang;
      localStorage.setItem(storageKey, currentLang);
      await render();
    });
  }
  render().catch((error) => {
    document.getElementById("language-body").textContent = error.message;
  });
}

boot();
