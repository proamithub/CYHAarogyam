document.addEventListener("DOMContentLoaded", () => {
    initAdminSidebar();
    initPasswordToggles();
    initSlugAutoGenerator();
    initImagePreviewPickers();
});

function initAdminSidebar() {
    const toggle = document.getElementById("adminSidebarToggle");
    const sidebar = document.getElementById("adminSidebar");
    if (!toggle || !sidebar) return;

    toggle.addEventListener("click", () => {
        sidebar.classList.toggle("is-open");
    });
}

function initPasswordToggles() {
    document.querySelectorAll("[data-toggle-password]").forEach(btn => {
        btn.addEventListener("click", () => {
            const targetId = btn.getAttribute("data-toggle-password");
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) return;

            const showing = input.type === "text";
            input.type = showing ? "password" : "text";
            btn.textContent = showing ? "Show" : "Hide";
        });
    });
}

function initSlugAutoGenerator() {
    const titleInput = document.querySelector("[data-slug-source]");
    const slugInput = document.querySelector("[data-slug-target]");
    if (!titleInput || !slugInput) return;

    const isEditing = slugInput.value.trim().length > 0;
    let manuallyEdited = isEditing;

    slugInput.addEventListener("input", () => {
        manuallyEdited = slugInput.value.trim().length > 0;
    });

    titleInput.addEventListener("input", () => {
        if (manuallyEdited) return;
        const generated = titleInput.value
            .toLowerCase()
            .trim()
            .replace(/[^a-z0-9\s-]/g, "")
            .replace(/\s+/g, "-")
            .replace(/-+/g, "-")
            .replace(/^-|-$/g, "");
        slugInput.value = generated;
    });
}

function initImagePreviewPickers() {
    const fileInput = document.getElementById("imageUploadInput");
    const urlInput = document.getElementById("imageUrlInput");
    const presetSelect = document.getElementById("presetImageSelect");
    const preview = document.getElementById("imagePreviewImg");
    if (!preview) return;

    presetSelect?.addEventListener("change", () => {
        if (presetSelect.value && urlInput) {
            urlInput.value = presetSelect.value;
            preview.src = presetSelect.value;
        }
    });

    urlInput?.addEventListener("input", () => {
        if (urlInput.value.trim()) {
            preview.src = urlInput.value.trim();
        }
    });

    fileInput?.addEventListener("change", () => {
        const file = fileInput.files?.[0];
        if (!file) return;
        const reader = new FileReader();
        reader.onload = e => {
            if (typeof e.target?.result === "string") {
                preview.src = e.target.result;
            }
        };
        reader.readAsDataURL(file);
    });
}


document.addEventListener("DOMContentLoaded", () => {
    initSettingTabs();
    initBlogEditorToolbar();
});

function initSettingTabs() {
    const tabs = document.querySelectorAll("[data-setting-tab]");
    const items = document.querySelectorAll("[data-setting-group]");
    if (!tabs.length || !items.length) return;

    tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            const group = tab.getAttribute("data-setting-tab");
            tabs.forEach(t => t.classList.toggle("is-active", t === tab));
            items.forEach(item => {
                item.style.display = (group === "all" || item.getAttribute("data-setting-group") === group) ? "block" : "none";
            });
        });
    });
}

function initBlogEditorToolbar() {
    const editor = document.getElementById("blogContentEditor");
    if (!editor) return;

    document.querySelectorAll("[data-insert-html]").forEach(btn => {
        btn.addEventListener("click", () => {
            const kind = btn.getAttribute("data-insert-html");
            const stamp = Math.floor(Date.now() / 1000) % 10000;
            let snippet = "";
            if (kind === "heading") snippet = `\n<h2 id="section-${stamp}">Section Title</h2>\n`;
            else if (kind === "paragraph") snippet = `<p>Write paragraph content here...</p>\n`;
            else if (kind === "list") snippet = `<ul>\n  <li>Key point 1</li>\n  <li>Key point 2</li>\n</ul>\n`;
            else if (kind === "bold") snippet = `<strong>Important text</strong>`;

            const start = editor.selectionStart ?? editor.value.length;
            const end = editor.selectionEnd ?? editor.value.length;
            editor.value = editor.value.slice(0, start) + snippet + editor.value.slice(end);
            editor.focus();
        });
    });
}
