document.addEventListener("DOMContentLoaded", () => {
    initMobileMenu();
    initGlobalSearch();
    initConsultationModal();
    initCarousels();
    initFaqAccordion();
    initFloatingBarAndBackToTop();
    initScrollReveal();
    initDoshaExplorer();
    initBlogReaderTools();
    initShopInquiryTray();
});

function initMobileMenu() {
    const toggleBtn = document.getElementById("mobileMenuToggle");
    const drawer = document.getElementById("mobileNavDrawer");
    if (!toggleBtn || !drawer) return;

    toggleBtn.addEventListener("click", () => {
        const isOpen = drawer.classList.toggle("is-open");
        toggleBtn.setAttribute("aria-expanded", String(isOpen));
    });

    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && drawer.classList.contains("is-open")) {
            drawer.classList.remove("is-open");
            toggleBtn.setAttribute("aria-expanded", "false");
        }
    });
}

function initGlobalSearch() {
    const toggleBtn = document.getElementById("searchToggleBtn");
    const bar = document.getElementById("globalSearchBar");
    const input = document.getElementById("globalSearchInput");
    const resultsBox = document.getElementById("globalSearchResults");
    if (!toggleBtn || !bar || !input || !resultsBox) return;

    let debounceTimer = null;

    const closeSearch = () => {
        bar.classList.remove("is-open");
        resultsBox.classList.remove("has-items");
    };

    toggleBtn.addEventListener("click", (e) => {
        e.stopPropagation();
        const isOpen = bar.classList.toggle("is-open");
        if (isOpen) {
            input.focus();
        } else {
            resultsBox.classList.remove("has-items");
        }
    });

    document.addEventListener("click", (e) => {
        if (bar.classList.contains("is-open") && !bar.contains(e.target) && !toggleBtn.contains(e.target)) {
            closeSearch();
        }
    });

    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && bar.classList.contains("is-open")) {
            closeSearch();
        }
    });

    input.addEventListener("input", () => {
        clearTimeout(debounceTimer);
        const term = input.value.trim();

        if (term.length < 2) {
            resultsBox.innerHTML = "";
            resultsBox.classList.remove("has-items");
            return;
        }

        debounceTimer = setTimeout(async () => {
            try {
                const res = await fetch(`/search/suggest?q=${encodeURIComponent(term)}`);
                if (!res.ok) return;
                const payload = await res.json();
                renderSearchResults(payload.data || [], resultsBox);
            } catch {
                resultsBox.classList.remove("has-items");
            }
        }, 220);
    });
}

function renderSearchResults(items, resultsBox) {
    if (!items.length) {
        resultsBox.innerHTML = '<div class="search-result-item"><span>No matching therapies, treatments, doctors, or articles found.</span></div>';
        resultsBox.classList.add("has-items");
        return;
    }

    const html = items.map(item => {
        const url = resolveItemUrl(item.itemType, item.slug);
        const priceHtml = item.price ? `<strong>&#8377;${Number(item.price).toLocaleString("en-IN")}</strong>` : "";
        return `
            <a class="search-result-item" href="${url}">
                <div>
                    <div style="font-weight:700; color:#162a21;">${escapeHtml(item.title)}</div>
                    <div style="font-size:0.82rem; color:#4c6257;">${escapeHtml(item.subtitle)}</div>
                </div>
                <div style="display:flex; align-items:center; gap:10px;">
                    ${priceHtml}
                    <span class="search-result-badge">${escapeHtml(item.itemType)}</span>
                </div>
            </a>`;
    }).join("");

    resultsBox.innerHTML = html;
    resultsBox.classList.add("has-items");
}

function resolveItemUrl(type, slug) {
    switch ((type || "").toLowerCase()) {
        case "therapy": return `/therapies/${slug}`;
        case "treatment": return `/treatments/${slug}`;
        case "doctor": return `/doctors/${slug}`;
        case "blog": return `/blog/${slug}`;
        case "product": return `/shop/${slug}`;
        default: return "/";
    }
}

function initFloatingBarAndBackToTop() {
    const bar = document.getElementById("floatingCtaBar");
    const topBtn = document.getElementById("backToTopBtn");
    if (!bar) return;

    const updateVisibility = () => {
        if (window.scrollY > 360) {
            bar.classList.add("is-visible");
        } else {
            bar.classList.remove("is-visible");
        }
    };

    window.addEventListener("scroll", updateVisibility, { passive: true });
    updateVisibility();

    topBtn?.addEventListener("click", () => {
        window.scrollTo({ top: 0, behavior: "smooth" });
    });
}

function initScrollReveal() {
    const nodes = document.querySelectorAll("[data-reveal]");
    if (!nodes.length) return;

    if (!("IntersectionObserver" in window)) {
        nodes.forEach(n => n.classList.add("is-revealed"));
        return;
    }

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("is-revealed");
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.08 });

    nodes.forEach(n => observer.observe(n));
}

function initDoshaExplorer() {
    const tabs = document.querySelectorAll("[data-dosha-tab]");
    const panels = document.querySelectorAll("[data-dosha-panel]");
    tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            const key = tab.getAttribute("data-dosha-tab");
            tabs.forEach(t => t.classList.toggle("is-active", t === tab));
            panels.forEach(p => {
                p.style.display = p.getAttribute("data-dosha-panel") === key ? "block" : "none";
            });
        });
    });

    const quizContainer = document.getElementById("prakritiQuickQuiz");
    if (!quizContainer) return;

    const questions = [
        {
            q: "1. How does your digestion usually feel?",
            opts: [
                { label: "Irregular, bloating, or dry constipation", dosha: "Vata" },
                { label: "Strong hunger, acidity, or warm burning", dosha: "Pitta" },
                { label: "Slow digestion, heaviness after meals", dosha: "Kapha" }
            ]
        },
        {
            q: "2. What best describes your sleep & mind?",
            opts: [
                { label: "Light sleeper, racing thoughts, restless", dosha: "Vata" },
                { label: "Sharp focus, gets irritable when hungry/hot", dosha: "Pitta" },
                { label: "Deep heavy sleep, calm but sluggish mornings", dosha: "Kapha" }
            ]
        },
        {
            q: "3. Which weather or body discomfort bothers you most?",
            opts: [
                { label: "Cold weather, dry skin, joint stiffness", dosha: "Vata" },
                { label: "Summer heat, skin rashes, acidity", dosha: "Pitta" },
                { label: "Damp weather, sinus congestion, weight gain", dosha: "Kapha" }
            ]
        },
        {
            q: "4. How is your daily energy pattern?",
            opts: [
                { label: "Quick bursts of energy, tires suddenly", dosha: "Vata" },
                { label: "Driven, intense, warm body temperature", dosha: "Pitta" },
                { label: "Steady endurance once moving", dosha: "Kapha" }
            ]
        }
    ];

    const guidance = {
        Vata: {
            title: "Vata-Dominant Balance (Air + Ether)",
            tip: "Favor warm freshly cooked meals with pure ghee, fixed sleep hours, and warm sesame-oil Abhyanga.",
            therapy: "Abhyanga (Ayurvedic Oil Massage)",
            href: "/therapies/abhyanga-ayurveda-oil-massage"
        },
        Pitta: {
            title: "Pitta-Dominant Balance (Fire + Water)",
            tip: "Choose cooling fennel-coriander water, balanced meal gaps, and calming Shirodhara / Virechana guidance.",
            therapy: "Shirodhara",
            href: "/therapies/shirodhara-therapy"
        },
        Kapha: {
            title: "Kapha-Dominant Balance (Earth + Water)",
            tip: "Prioritize light warm spiced foods, brisk morning movement, and invigorating Udwartana or Swedana.",
            therapy: "Swedana (Herbal Steam Therapy)",
            href: "/therapies/swedana-herbal-steam"
        }
    };

    let stepIndex = 0;
    const scores = { Vata: 0, Pitta: 0, Kapha: 0 };

    const renderStep = () => {
        if (stepIndex >= questions.length) {
            const topDosha = Object.keys(scores).reduce((a, b) => scores[a] >= scores[b] ? a : b);
            const g = guidance[topDosha];
            quizContainer.innerHTML = `
                <span class="eyebrow" style="color:#f3d79b;">Your Indicative Prakriti Tendency</span>
                <h3 style="margin:6px 0 8px; font-family:var(--font-serif); font-size:1.45rem; color:#ffffff;">${escapeHtml(g.title)}</h3>
                <p style="margin:0 0 16px; color:#d8e4db; font-size:0.92rem;">${escapeHtml(g.tip)}</p>
                <div style="display:flex; flex-wrap:wrap; gap:10px;">
                    <button type="button" class="btn btn-gold btn-sm" data-open-consultation data-interest-module="Prakriti" data-interest-title="${escapeHtml(g.title)}">Confirm with Doctor</button>
                    <a href="${g.href}" class="btn btn-light btn-sm">Suggested: ${escapeHtml(g.therapy)}</a>
                    <button type="button" id="retakeDoshaQuizBtn" class="btn btn-outline btn-sm" style="background:transparent; color:#ffffff; border-color:rgba(255,255,255,0.3);">Retake</button>
                </div>`;
            document.getElementById("retakeDoshaQuizBtn")?.addEventListener("click", () => {
                stepIndex = 0;
                scores.Vata = 0; scores.Pitta = 0; scores.Kapha = 0;
                renderStep();
            });
            return;
        }

        const curr = questions[stepIndex];
        quizContainer.innerHTML = `
            <div style="font-size:0.78rem; font-weight:700; color:#f3d79b; letter-spacing:0.06em; margin-bottom:6px;">STEP ${stepIndex + 1} OF ${questions.length}</div>
            <h3 style="margin:0 0 14px; font-size:1.12rem; color:#ffffff;">${escapeHtml(curr.q)}</h3>
            <div>
                ${curr.opts.map(o => `<button type="button" class="quiz-option-btn" data-quiz-pick="${o.dosha}">${escapeHtml(o.label)}</button>`).join("")}
            </div>`;

        quizContainer.querySelectorAll("[data-quiz-pick]").forEach(btn => {
            btn.addEventListener("click", () => {
                const picked = btn.getAttribute("data-quiz-pick");
                if (picked && picked in scores) scores[picked]++;
                stepIndex++;
                renderStep();
            });
        });
    };

    renderStep();
}

function initBlogReaderTools() {
    const progress = document.getElementById("readingProgressBar");
    const prose = document.getElementById("articleProseBody");
    if (progress && prose) {
        window.addEventListener("scroll", () => {
            const rect = prose.getBoundingClientRect();
            const total = prose.offsetHeight - window.innerHeight * 0.4;
            const passed = Math.max(0, -rect.top + 120);
            const pct = total > 0 ? Math.min(100, Math.round((passed / total) * 100)) : 0;
            progress.style.width = `${pct}%`;
        }, { passive: true });
    }

    let fontScale = 1.03;
    document.getElementById("fontDecreaseBtn")?.addEventListener("click", () => {
        if (!prose) return;
        fontScale = Math.max(0.9, fontScale - 0.08);
        prose.style.fontSize = `${fontScale}rem`;
    });
    document.getElementById("fontIncreaseBtn")?.addEventListener("click", () => {
        if (!prose) return;
        fontScale = Math.min(1.32, fontScale + 0.08);
        prose.style.fontSize = `${fontScale}rem`;
    });

    const copyBtn = document.getElementById("copyArticleLinkBtn");
    copyBtn?.addEventListener("click", async () => {
        try {
            await navigator.clipboard.writeText(window.location.href);
            copyBtn.textContent = "Link Copied!";
            setTimeout(() => { copyBtn.textContent = "Copy Link"; }, 2000);
        } catch {
            copyBtn.textContent = "Copy URL from bar";
        }
    });
}

function initShopInquiryTray() {
    const tray = document.getElementById("shopInquiryTray");
    const countEl = document.getElementById("shopTrayCount");
    const summaryEl = document.getElementById("shopTrayItemsText");
    const waBtn = document.getElementById("shopTrayWhatsappBtn");
    const clearBtn = document.getElementById("shopTrayClearBtn");
    if (!tray || !waBtn) return;

    const selected = new Map();
    const baseWa = waBtn.getAttribute("data-whatsapp-number") || "917309920930";

    const refresh = () => {
        if (selected.size === 0) {
            tray.classList.remove("is-visible");
            return;
        }

        const list = Array.from(selected.values());
        if (countEl) countEl.textContent = String(list.length);
        if (summaryEl) summaryEl.textContent = list.map(i => `${i.name} (₹${i.price})`).join(", ");

        const msg = `Hello Aarogyam Shri Ayurveda, I would like to inquire/order these formulations: ${list.map(i => i.name).join(", ")}`;
        waBtn.href = `https://wa.me/${baseWa}?text=${encodeURIComponent(msg)}`;
        tray.classList.add("is-visible");
    };

    document.querySelectorAll("[data-add-inquiry]").forEach(btn => {
        btn.addEventListener("click", () => {
            const slug = btn.getAttribute("data-product-slug") || "";
            const name = btn.getAttribute("data-product-name") || "";
            const price = btn.getAttribute("data-product-price") || "";
            if (!slug) return;

            if (selected.has(slug)) {
                selected.delete(slug);
                btn.textContent = "+ Add to Inquiry";
            } else {
                selected.set(slug, { name, price });
                btn.textContent = "✓ Added";
            }
            refresh();
        });
    });

    clearBtn?.addEventListener("click", () => {
        selected.clear();
        document.querySelectorAll("[data-add-inquiry]").forEach(btn => {
            btn.textContent = "+ Add to Inquiry";
        });
        refresh();
    });
}

function initConsultationModal() {
    const backdrop = document.getElementById("consultationModalBackdrop");
    const closeBtn = document.getElementById("closeConsultationModal");
    const form = document.getElementById("consultationModalForm");
    const formWrap = document.getElementById("modalFormContainer");
    const successBox = document.getElementById("modalBookingSuccess");
    const errorBox = document.getElementById("modalFormError");
    const interestBanner = document.getElementById("modalInterestBanner");
    const interestModuleInput = document.getElementById("modalInterestModule");
    const interestTitleInput = document.getElementById("modalInterestTitle");
    const modeInput = document.getElementById("modalPreferredMode");
    const modeButtons = document.querySelectorAll("[data-mode-option]");
    const bookAnotherBtn = document.getElementById("bookAnotherBtn");

    if (!backdrop || !form) return;

    const openModal = (moduleName = "", titleName = "") => {
        if (interestModuleInput) interestModuleInput.value = moduleName || "";
        if (interestTitleInput) interestTitleInput.value = titleName || "";

        if (interestBanner) {
            if (titleName) {
                interestBanner.textContent = `Selected: ${titleName}`;
                interestBanner.style.display = "block";
            } else {
                interestBanner.style.display = "none";
            }
        }

        if (formWrap) formWrap.style.display = "block";
        if (successBox) successBox.classList.remove("is-visible");
        if (errorBox) errorBox.classList.remove("is-visible");
        backdrop.classList.add("is-open");
        document.body.style.overflow = "hidden";
    };

    const closeModal = () => {
        backdrop.classList.remove("is-open");
        document.body.style.overflow = "";
    };

    document.addEventListener("click", (e) => {
        const trigger = e.target.closest("[data-open-consultation]");
        if (!trigger) return;
        e.preventDefault();
        openModal(
            trigger.getAttribute("data-interest-module") || "",
            trigger.getAttribute("data-interest-title") || ""
        );
    });

    closeBtn?.addEventListener("click", closeModal);
    backdrop.addEventListener("click", (e) => {
        if (e.target === backdrop) closeModal();
    });
    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && backdrop.classList.contains("is-open")) closeModal();
    });

    modeButtons.forEach(btn => {
        btn.addEventListener("click", () => {
            modeButtons.forEach(b => b.classList.remove("is-selected"));
            btn.classList.add("is-selected");
            if (modeInput) modeInput.value = btn.getAttribute("data-mode-option") || "In-Person";
        });
    });

    bookAnotherBtn?.addEventListener("click", () => {
        form.reset();
        if (formWrap) formWrap.style.display = "block";
        if (successBox) successBox.classList.remove("is-visible");
    });

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        if (!errorBox) return;
        errorBox.classList.remove("is-visible");

        const submitBtn = form.querySelector('button[type="submit"]');
        if (submitBtn) submitBtn.disabled = true;

        const payload = {
            fullName: document.getElementById("modalFullName")?.value || "",
            phoneNumber: document.getElementById("modalPhoneNumber")?.value || "",
            city: document.getElementById("modalCity")?.value || null,
            preferredMode: modeInput?.value || "In-Person",
            healthConcern: document.getElementById("modalConcern")?.value || null,
            interestModule: interestModuleInput?.value || null,
            interestTitle: interestTitleInput?.value || null,
            sourceChannel: "Web"
        };

        try {
            const res = await fetch("/consultation/book-ajax", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });

            const json = await res.json();
            if (!res.ok || !json.success) {
                const detail = Array.isArray(json.errors) && json.errors.length ? json.errors.join(" ") : (json.message || "Unable to submit request.");
                errorBox.textContent = detail;
                errorBox.classList.add("is-visible");
                return;
            }

            const codeEl = document.getElementById("modalBookingCode");
            if (codeEl && json.data?.bookingCode) {
                codeEl.textContent = json.data.bookingCode;
            }
            if (formWrap) formWrap.style.display = "none";
            if (successBox) successBox.classList.add("is-visible");
        } catch {
            errorBox.textContent = "Network error occurred. Please call our clinic directly.";
            errorBox.classList.add("is-visible");
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    });
}

function initCarousels() {
    document.querySelectorAll("[data-carousel-prev], [data-carousel-next]").forEach(btn => {
        btn.addEventListener("click", () => {
            const targetId = btn.getAttribute("data-carousel-target");
            const track = targetId ? document.getElementById(targetId) : null;
            if (!track) return;

            const direction = btn.hasAttribute("data-carousel-next") ? 1 : -1;
            track.scrollBy({ left: direction * 340, behavior: "smooth" });
        });
    });
}

function initFaqAccordion() {
    const items = document.querySelectorAll(".faq-item");
    items.forEach(item => {
        const trigger = item.querySelector(".faq-trigger");
        trigger?.addEventListener("click", () => {
            const isOpen = item.classList.toggle("is-open");
            trigger.setAttribute("aria-expanded", String(isOpen));
        });
    });

    const showMoreBtn = document.getElementById("toggleAllFaqsBtn");
    if (showMoreBtn) {
        const defaultLabel = showMoreBtn.textContent.trim();
        showMoreBtn.addEventListener("click", () => {
            const hiddenItems = document.querySelectorAll(".faq-item.is-hidden-faq");
            const expanding = showMoreBtn.getAttribute("data-expanded") !== "true";
            hiddenItems.forEach(el => {
                el.style.display = expanding ? "block" : "none";
            });
            showMoreBtn.setAttribute("data-expanded", String(expanding));
            showMoreBtn.textContent = expanding ? "Show fewer questions" : defaultLabel;
        });
    }
}

function escapeHtml(text) {
    const div = document.createElement("div");
    div.textContent = text || "";
    return div.innerHTML;
}
