// HireFlow shared client helpers: skeleton loaders, reusable CV popup viewer, DaisyUI countdown clock
document.addEventListener("DOMContentLoaded", () => {
    const skeletonTemplate = document.getElementById("hf-skeleton-template");

    document.querySelectorAll("form[data-hf-skeleton-target]").forEach(form => {
        form.addEventListener("submit", () => {
            const targetSelector = form.getAttribute("data-hf-skeleton-target");
            const target = targetSelector ? document.querySelector(targetSelector) : null;
            if (target && skeletonTemplate) {
                target.innerHTML = skeletonTemplate.innerHTML;
            }
        });
    });

    document.querySelectorAll("a[data-hf-nav-skeleton]").forEach(link => {
        link.addEventListener("click", event => {
            if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
            const mainFeed = document.querySelector("[data-hf-feed]");
            if (mainFeed && skeletonTemplate) {
                setTimeout(() => {
                    mainFeed.innerHTML = skeletonTemplate.innerHTML;
                }, 120);
            }
        });
    });

    // Show CV eye-icon preview button immediately when a local PDF is chosen
    document.querySelectorAll("input[type='file'][data-hf-cv-input]").forEach(fileInput => {
        let localBlobUrl = null;
        fileInput.addEventListener("change", () => {
            const btnId = fileInput.getAttribute("data-hf-cv-input");
            const btn = btnId ? document.getElementById(btnId) : null;
            if (!btn) return;

            if (localBlobUrl) {
                URL.revokeObjectURL(localBlobUrl);
                localBlobUrl = null;
            }

            const file = fileInput.files && fileInput.files[0];
            if (file && (file.type === "application/pdf" || file.name.toLowerCase().endsWith(".pdf"))) {
                localBlobUrl = URL.createObjectURL(file);
                btn.setAttribute("data-hf-cv-url", localBlobUrl);
                btn.setAttribute("data-hf-cv-title", file.name);
                btn.classList.remove("hidden");
            }
        });
    });

    // Reusable PDF/CV popup viewer (opens inline blob URL in a standalone browser window)
    document.addEventListener("click", async event => {
        const btn = event.target.closest("[data-hf-cv-view]");
        if (!btn) return;

        const url = btn.getAttribute("data-hf-cv-url");
        if (!url) return;

        const width = 980;
        const height = 720;
        const left = Math.max(0, Math.round((window.screen.width - width) / 2));
        const top = Math.max(0, Math.round((window.screen.height - height) / 2));
        const features = `width=${width},height=${height},left=${left},top=${top},resizable=yes,scrollbars=yes`;

        if (url.startsWith("blob:")) {
            const popup = window.open(url, "_blank", features);
            if (!popup) window.open(url, "_blank");
            return;
        }

        const originalDisabled = btn.disabled;
        btn.disabled = true;

        try {
            const response = await fetch(url, { credentials: "same-origin" });
            if (!response.ok) throw new Error("Unable to load document.");

            const arrayBuffer = await response.arrayBuffer();
            const blob = new Blob([arrayBuffer], { type: "application/pdf" });
            const blobUrl = URL.createObjectURL(blob);

            const popup = window.open(blobUrl, "_blank", features);
            if (!popup) {
                window.open(blobUrl, "_blank");
            }
            setTimeout(() => URL.revokeObjectURL(blobUrl), 60000);
        } catch {
            window.open(url, "_blank", features);
        } finally {
            btn.disabled = originalDisabled;
        }
    });

    // Reusable DaisyUI countdown clock updater
    const countdownEls = Array.from(document.querySelectorAll("[data-hf-countdown]"));
    if (countdownEls.length > 0) {
        const updateCountdowns = () => {
            const now = Date.now();
            countdownEls.forEach(el => {
                const iso = el.getAttribute("data-hf-countdown");
                const target = iso ? Date.parse(iso) : NaN;
                if (Number.isNaN(target)) return;

                const diffSec = Math.floor((target - now) / 1000);
                const valuesWrap = el.querySelector("[data-hf-countdown-values]");
                const doneBadge = el.querySelector("[data-hf-countdown-done]");

                if (diffSec <= 0) {
                    if (valuesWrap) valuesWrap.classList.add("hidden");
                    if (doneBadge) doneBadge.classList.remove("hidden");
                    return;
                }

                const days = Math.min(99, Math.floor(diffSec / 86400));
                const hours = Math.floor((diffSec % 86400) / 3600);
                const minutes = Math.floor((diffSec % 3600) / 60);
                const seconds = diffSec % 60;

                const setVal = (sel, val) => {
                    const node = el.querySelector(sel);
                    if (node) node.style.setProperty("--value", String(val));
                };

                setVal("[data-hf-cd-d]", days);
                setVal("[data-hf-cd-h]", hours);
                setVal("[data-hf-cd-m]", minutes);
                setVal("[data-hf-cd-s]", seconds);
            });
        };

        updateCountdowns();
        setInterval(updateCountdowns, 1000);
    }

    // Reusable slide-over drawer (e.g., Notifications frosted glass sidebar)
    const openDrawer = id => {
        const panel = document.getElementById(id);
        const backdrop = document.getElementById(`${id}-backdrop`);
        if (panel) {
            panel.classList.add("is-open");
            panel.setAttribute("aria-hidden", "false");
        }
        if (backdrop) backdrop.classList.add("is-open");
    };

    const closeDrawer = id => {
        const panel = document.getElementById(id);
        const backdrop = document.getElementById(`${id}-backdrop`);
        if (panel) {
            panel.classList.remove("is-open");
            panel.setAttribute("aria-hidden", "true");
        }
        if (backdrop) backdrop.classList.remove("is-open");
    };

    const setDrawerMode = mode => {
        const notifView = document.getElementById("hf-drawer-notifications-view");
        const aiView = document.getElementById("hf-drawer-ai-fit-view");
        if (!notifView || !aiView) return;

        if (mode === "ai-fit") {
            notifView.classList.add("hidden");
            aiView.classList.remove("hidden");
            aiView.classList.add("flex");
        } else {
            aiView.classList.add("hidden");
            aiView.classList.remove("flex");
            notifView.classList.remove("hidden");
        }
    };

    document.addEventListener("click", event => {
        const opener = event.target.closest("[data-hf-drawer-open]");
        if (opener) {
            const targetId = opener.getAttribute("data-hf-drawer-open");
            if (targetId === "hf-notification-drawer") {
                setDrawerMode("notifications");
            }
            openDrawer(targetId);
            return;
        }
        const closer = event.target.closest("[data-hf-drawer-close]");
        if (closer) {
            closeDrawer(closer.getAttribute("data-hf-drawer-close"));
        }
    });

    // AI Profile Summary generation (My Profile sidebar)
    const summaryForm = document.getElementById("hf-generate-summary-form");
    if (summaryForm) {
        summaryForm.addEventListener("submit", async event => {
            event.preventDefault();
            const btn = document.getElementById("hf-generate-summary-btn");
            const skeleton = document.getElementById("hf-summary-skeleton");
            const resultEl = document.getElementById("hf-summary-result");

            if (btn) btn.classList.add("hidden");
            if (resultEl) resultEl.classList.add("hidden");
            if (skeleton) skeleton.classList.remove("hidden");

            try {
                const response = await fetch(summaryForm.action, {
                    method: "POST",
                    body: new FormData(summaryForm),
                    credentials: "same-origin"
                });
                const payload = await response.json();

                if (skeleton) skeleton.classList.add("hidden");

                if (payload.success && payload.summary) {
                    summaryForm.remove();
                    if (resultEl) {
                        resultEl.textContent = payload.summary;
                        resultEl.className = "text-sm text-ink-secondary m-0 leading-snug";
                    }
                } else {
                    if (btn) btn.classList.remove("hidden");
                    if (resultEl) {
                        resultEl.textContent = payload.message || "Complete your profile to generate summary";
                        resultEl.className = "text-xs text-error m-0 pt-1";
                    }
                }
            } catch {
                if (skeleton) skeleton.classList.add("hidden");
                if (btn) btn.classList.remove("hidden");
                if (resultEl) {
                    resultEl.textContent = "Unable to generate summary right now.";
                    resultEl.className = "text-xs text-error m-0 pt-1";
                }
            }
        });
    }

    // AI Job Application Skill Fit Analysis (opens frosted-glass notification drawer)
    const analyzeBtn = document.getElementById("hf-analyze-fit-btn");
    if (analyzeBtn) {
        analyzeBtn.addEventListener("click", async () => {
            const form = analyzeBtn.closest("form");
            const url = analyzeBtn.getAttribute("data-hf-analyze-url");
            if (!form || !url) return;

            const skeleton = document.getElementById("hf-ai-fit-skeleton");
            const errorBox = document.getElementById("hf-ai-fit-error");
            const contentBox = document.getElementById("hf-ai-fit-content");

            setDrawerMode("ai-fit");
            if (skeleton) skeleton.classList.remove("hidden");
            if (errorBox) errorBox.classList.add("hidden");
            if (contentBox) contentBox.classList.add("hidden");
            openDrawer("hf-notification-drawer");

            const renderList = (id, items) => {
                const ul = document.getElementById(id);
                if (!ul) return;
                ul.innerHTML = "";
                const list = Array.isArray(items) && items.length > 0 ? items : ["None noted."];
                list.forEach(text => {
                    const li = document.createElement("li");
                    li.textContent = text;
                    ul.appendChild(li);
                });
            };

            try {
                const response = await fetch(url, {
                    method: "POST",
                    body: new FormData(form),
                    credentials: "same-origin"
                });
                const payload = await response.json();
                if (skeleton) skeleton.classList.add("hidden");

                if (!response.ok || !payload.success || !payload.data) {
                    const msg = (payload.errors && payload.errors.join(" ")) || "Check all required application fields and CV.";
                    if (errorBox) {
                        errorBox.textContent = msg;
                        errorBox.classList.remove("hidden");
                    }
                    return;
                }

                const pct = Math.max(0, Math.min(100, Number(payload.data.fitPercentage) || 0));
                const circumference = 263.89;
                const ring = document.getElementById("hf-ai-fit-ring");
                const pctText = document.getElementById("hf-ai-fit-percent");

                if (pctText) pctText.textContent = `${pct}%`;
                if (contentBox) contentBox.classList.remove("hidden");
                if (ring) {
                    ring.style.strokeDashoffset = String(circumference);
                    requestAnimationFrame(() => {
                        ring.style.strokeDashoffset = String(circumference - (pct / 100) * circumference);
                    });
                }

                const profile = payload.data.profile || {};
                const cover = payload.data.coverLetter || {};
                const cv = payload.data.cv || {};

                renderList("hf-ai-profile-good", profile.goodFitPoints);
                renderList("hf-ai-profile-gaps", profile.gapPoints);
                renderList("hf-ai-profile-improvements", profile.improvementPoints);

                renderList("hf-ai-cover-good", cover.goodFitPoints);
                renderList("hf-ai-cover-gaps", cover.gapPoints);
                renderList("hf-ai-cover-improvements", cover.improvementPoints);

                renderList("hf-ai-cv-good", cv.goodFitPoints);
                renderList("hf-ai-cv-gaps", cv.gapPoints);
                renderList("hf-ai-cv-improvements", cv.improvementPoints);
            } catch {
                if (skeleton) skeleton.classList.add("hidden");
                if (errorBox) {
                    errorBox.textContent = "Unable to analyze skill fit right now.";
                    errorBox.classList.remove("hidden");
                }
            }
        });
    }

    document.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            document.querySelectorAll(".hf-drawer-panel.is-open").forEach(panel => {
                closeDrawer(panel.id);
            });
        }
    });

    // Reusable DaisyUI Cally date picker sync
    document.querySelectorAll("[data-hf-datepicker]").forEach(wrap => {
        const cal = wrap.querySelector("[data-hf-dp-calendar]");
        const input = wrap.querySelector("[data-hf-dp-input]");
        const label = wrap.querySelector("[data-hf-dp-label]");
        const popover = wrap.querySelector("[popover]");
        if (!cal || !input || !label) return;

        cal.addEventListener("change", () => {
            const val = cal.value || "";
            input.value = val;
            label.textContent = val || "Select date";
            label.classList.toggle("text-ink-muted", !val);
            label.classList.toggle("text-ink", !!val);
            if (popover && typeof popover.hidePopover === "function") {
                popover.hidePopover();
            }
        });
    });

    // Global DaisyUI toast dismissal + auto-hide
    const dismissToast = toast => {
        if (!toast) return;
        toast.style.transition = "opacity 0.25s ease, transform 0.25s ease";
        toast.style.opacity = "0";
        toast.style.transform = "translateY(8px)";
        setTimeout(() => toast.remove(), 260);
    };

    document.addEventListener("click", event => {
        const closeBtn = event.target.closest("[data-hf-toast-close]");
        if (closeBtn) dismissToast(closeBtn.closest("[data-hf-toast]"));
    });

    const toastContainer = document.getElementById("hf-toast-container");
    if (toastContainer) {
        const delay = Number(toastContainer.getAttribute("data-hf-toast-auto-dismiss") || 4500);
        if (delay > 0) {
            setTimeout(() => {
                toastContainer.querySelectorAll("[data-hf-toast]").forEach(dismissToast);
            }, delay);
        }
    }

    // Reusable DaisyUI confirmation modal for withdraw / destructive forms
    const confirmModal = document.getElementById("hf-confirm-modal");
    const confirmTitle = document.getElementById("hf-confirm-modal-title");
    const confirmMessage = document.getElementById("hf-confirm-modal-message");
    const confirmAccept = document.getElementById("hf-confirm-modal-accept");
    let pendingForm = null;

    if (confirmModal && confirmAccept) {
        document.addEventListener("submit", event => {
            const form = event.target;
            if (!form.matches("form[data-hf-confirm-modal]")) return;
            if (form.dataset.hfConfirmed === "true") {
                form.dataset.hfConfirmed = "";
                return;
            }

            event.preventDefault();
            pendingForm = form;
            if (confirmTitle) confirmTitle.textContent = form.getAttribute("data-hf-confirm-title") || "Confirm Action";
            if (confirmMessage) confirmMessage.textContent = form.getAttribute("data-hf-confirm-modal") || "Are you sure?";
            confirmAccept.textContent = form.getAttribute("data-hf-confirm-label") || "Confirm";
            confirmModal.showModal();
        });

        confirmAccept.addEventListener("click", () => {
            if (!pendingForm) return;
            const formToSubmit = pendingForm;
            pendingForm = null;
            formToSubmit.dataset.hfConfirmed = "true";
            confirmModal.close();
            formToSubmit.submit();
        });

        confirmModal.addEventListener("close", () => {
            pendingForm = null;
        });
    }
});
