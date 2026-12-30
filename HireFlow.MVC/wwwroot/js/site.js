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

    // Reusable searchable multi-select skill dropdown
    const skillSelectors = Array.from(document.querySelectorAll("[data-hf-skill-selector]"));
    const closeAllSkillMenus = except => {
        skillSelectors.forEach(root => {
            if (root === except) return;
            const menu = root.querySelector("[data-hf-skill-menu]");
            const trigger = root.querySelector("[data-hf-skill-trigger]");
            const chevron = root.querySelector("[data-hf-skill-chevron]");
            if (menu) menu.classList.add("hidden");
            if (trigger) trigger.setAttribute("aria-expanded", "false");
            if (chevron) chevron.classList.remove("rotate-180");
        });
    };

    skillSelectors.forEach(root => {
        const inputName = root.getAttribute("data-input-name") || "SelectedSkillIds";
        const rawMax = root.getAttribute("data-max-items");
        const maxItems = rawMax ? Number(rawMax) : null;
        const trigger = root.querySelector("[data-hf-skill-trigger]");
        const chevron = root.querySelector("[data-hf-skill-chevron]");
        const menu = root.querySelector("[data-hf-skill-menu]");
        const searchInput = root.querySelector("[data-hf-skill-search]");
        const inputsWrap = root.querySelector("[data-hf-skill-inputs]");
        const chipsWrap = root.querySelector("[data-hf-skill-chips]");
        const placeholderEl = root.querySelector("[data-hf-skill-placeholder]");
        const countEl = root.querySelector("[data-hf-skill-count]");
        const clearBtn = root.querySelector("[data-hf-skill-clear]");
        const limitMsg = root.querySelector("[data-hf-skill-limit-msg]");
        const emptyMsg = root.querySelector("[data-hf-skill-empty]");
        const catButtons = Array.from(root.querySelectorAll("[data-hf-skill-cat]"));
        const options = Array.from(root.querySelectorAll("[data-hf-skill-option]"));

        const skillNameById = new Map();
        options.forEach(opt => {
            skillNameById.set(opt.getAttribute("data-skill-id"), opt.getAttribute("data-skill-name") || "");
        });

        const selected = new Set(
            Array.from(inputsWrap ? inputsWrap.querySelectorAll("input[type='hidden']") : [])
                .map(el => el.value)
                .filter(id => skillNameById.has(id))
        );

        let activeCategory = "";

        const syncState = () => {
            if (inputsWrap) {
                inputsWrap.innerHTML = "";
                selected.forEach(id => {
                    const input = document.createElement("input");
                    input.type = "hidden";
                    input.name = inputName;
                    input.value = id;
                    inputsWrap.appendChild(input);
                });
            }

            if (chipsWrap) {
                chipsWrap.innerHTML = "";
                selected.forEach(id => {
                    const name = skillNameById.get(id) || id;
                    const chip = document.createElement("span");
                    chip.className = "badge badge-sm badge-soft badge-primary gap-1 py-2.5 font-medium";
                    chip.setAttribute("data-chip-id", id);

                    const text = document.createElement("span");
                    text.textContent = name;

                    const removeBtn = document.createElement("button");
                    removeBtn.type = "button";
                    removeBtn.setAttribute("data-hf-skill-remove", id);
                    removeBtn.className = "hover:opacity-70 font-bold leading-none ml-0.5 cursor-pointer";
                    removeBtn.setAttribute("aria-label", `Remove ${name}`);
                    removeBtn.innerHTML = "&times;";

                    chip.appendChild(text);
                    chip.appendChild(removeBtn);
                    chipsWrap.appendChild(chip);
                });
            }

            if (placeholderEl) {
                placeholderEl.classList.toggle("hidden", selected.size > 0);
            }

            if (countEl) {
                if (maxItems) {
                    countEl.textContent = `${selected.size} / ${maxItems}`;
                    countEl.classList.remove("hidden");
                } else if (selected.size > 0) {
                    countEl.textContent = `${selected.size} selected`;
                    countEl.classList.remove("hidden");
                } else {
                    countEl.textContent = "";
                    countEl.classList.add("hidden");
                }
            }

            if (clearBtn) {
                clearBtn.classList.toggle("hidden", selected.size === 0);
            }

            const atLimit = Boolean(maxItems && selected.size >= maxItems);
            if (limitMsg) {
                limitMsg.classList.toggle("hidden", !atLimit);
            }

            options.forEach(opt => {
                const id = opt.getAttribute("data-skill-id");
                const isSel = selected.has(id);
                const checkBox = opt.querySelector("[data-hf-skill-check]");
                const checkSvg = checkBox ? checkBox.querySelector("svg") : null;

                opt.setAttribute("aria-pressed", isSel ? "true" : "false");
                opt.classList.toggle("opacity-50", atLimit && !isSel);

                if (checkBox) {
                    checkBox.classList.toggle("bg-primary", isSel);
                    checkBox.classList.toggle("border-primary", isSel);
                    checkBox.classList.toggle("text-primary-content", isSel);
                    checkBox.classList.toggle("border-base-300", !isSel);
                    checkBox.classList.toggle("bg-base-100", !isSel);
                }
                if (checkSvg) {
                    checkSvg.classList.toggle("hidden", !isSel);
                }
            });
        };

        const applyFilter = () => {
            const query = (searchInput ? searchInput.value : "").trim().toLowerCase();
            let visibleCount = 0;

            options.forEach(opt => {
                const name = (opt.getAttribute("data-skill-name") || "").toLowerCase();
                const cat = opt.getAttribute("data-skill-category") || "";
                const catMatch = !activeCategory || cat === activeCategory;
                const textMatch = !query || name.includes(query) || cat.toLowerCase().includes(query);
                const show = catMatch && textMatch;
                opt.classList.toggle("hidden", !show);
                if (show) visibleCount++;
            });

            if (emptyMsg) {
                emptyMsg.classList.toggle("hidden", visibleCount > 0);
            }
        };

        const toggleMenu = forceOpen => {
            if (!menu || !trigger) return;
            const shouldOpen = typeof forceOpen === "boolean" ? forceOpen : menu.classList.contains("hidden");
            if (shouldOpen) {
                closeAllSkillMenus(root);
                menu.classList.remove("hidden");
                trigger.setAttribute("aria-expanded", "true");
                if (chevron) chevron.classList.add("rotate-180");
                if (searchInput) {
                    setTimeout(() => searchInput.focus(), 10);
                }
            } else {
                menu.classList.add("hidden");
                trigger.setAttribute("aria-expanded", "false");
                if (chevron) chevron.classList.remove("rotate-180");
            }
        };

        if (trigger) {
            trigger.addEventListener("click", event => {
                if (event.target.closest("[data-hf-skill-remove]")) return;
                toggleMenu();
            });
            trigger.addEventListener("keydown", event => {
                if (event.key === "Enter" || event.key === " ") {
                    event.preventDefault();
                    toggleMenu();
                }
            });
        }

        if (searchInput) {
            searchInput.addEventListener("input", applyFilter);
            searchInput.addEventListener("keydown", event => {
                if (event.key === "Enter") {
                    event.preventDefault();
                }
            });
        }

        catButtons.forEach(btn => {
            btn.addEventListener("click", () => {
                activeCategory = btn.getAttribute("data-hf-skill-cat") || "";
                catButtons.forEach(b => {
                    const isActive = b === btn;
                    b.classList.toggle("btn-primary", isActive);
                    b.classList.toggle("btn-ghost", !isActive);
                });
                applyFilter();
            });
        });

        root.addEventListener("click", event => {
            const removeBtn = event.target.closest("[data-hf-skill-remove]");
            if (removeBtn) {
                event.stopPropagation();
                selected.delete(removeBtn.getAttribute("data-hf-skill-remove"));
                syncState();
                return;
            }

            const optionBtn = event.target.closest("[data-hf-skill-option]");
            if (optionBtn) {
                const id = optionBtn.getAttribute("data-skill-id");
                if (selected.has(id)) {
                    selected.delete(id);
                } else {
                    if (maxItems && selected.size >= maxItems) {
                        if (limitMsg) limitMsg.classList.remove("hidden");
                        return;
                    }
                    selected.add(id);
                }
                syncState();
            }
        });

        if (clearBtn) {
            clearBtn.addEventListener("click", () => {
                selected.clear();
                syncState();
            });
        }

        syncState();
        applyFilter();
    });

    if (skillSelectors.length > 0) {
        document.addEventListener("click", event => {
            if (!event.target.closest("[data-hf-skill-selector]")) {
                closeAllSkillMenus(null);
            }
        });

        document.addEventListener("keydown", event => {
            if (event.key === "Escape") {
                closeAllSkillMenus(null);
            }
        });
    }

    // Helper: show dynamic DaisyUI toast
    const showToast = (message, isError = false) => {
        let container = document.getElementById("hf-toast-container");
        if (!container) {
            container = document.createElement("div");
            container.id = "hf-toast-container";
            container.className = "toast toast-bottom toast-end z-50";
            document.body.appendChild(container);
        }
        const toast = document.createElement("div");
        toast.setAttribute("data-hf-toast", "");
        toast.className = `alert ${isError ? "alert-error" : "alert-success"} shadow-md text-sm py-2.5 px-4 rounded-xl`;
        toast.textContent = message;
        container.appendChild(toast);
        setTimeout(() => {
            toast.style.transition = "opacity 0.25s ease, transform 0.25s ease";
            toast.style.opacity = "0";
            toast.style.transform = "translateY(8px)";
            setTimeout(() => toast.remove(), 260);
        }, 3200);
    };

    // Reusable Left-Side Filter Sidebar + live JS search + pagination
    document.querySelectorAll("[data-hf-filter-sidebar]").forEach(sidebar => {
        const targetSel = sidebar.getAttribute("data-target");
        const listEl = targetSel ? document.querySelector(targetSel) : null;
        if (!listEl) return;

        const searchInput = sidebar.querySelector("[data-hf-filter-search]");
        const clearBtn = sidebar.querySelector("[data-hf-filter-clear]");
        const groups = Array.from(sidebar.querySelectorAll("[data-hf-filter-group]"));
        const checkboxes = Array.from(sidebar.querySelectorAll("[data-hf-filter-checkbox]"));
        const items = Array.from(listEl.querySelectorAll("[data-hf-filter-item]"));
        const section = sidebar.closest(".grid") || document;
        const countEl = section.querySelector("[data-hf-filter-count]");
        const emptyEl = section.querySelector("[data-hf-filter-empty]");
        const paginationEl = section.querySelector("[data-hf-pagination]");
        const pageSize = Number(sidebar.getAttribute("data-page-size") || 0);
        let currentPage = 1;

        const renderPagination = totalPages => {
            if (!paginationEl || pageSize <= 0) return;
            paginationEl.innerHTML = "";
            if (totalPages <= 1) return;

            const join = document.createElement("div");
            join.className = "join";

            const makeBtn = (label, page, disabled, active) => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.textContent = label;
                btn.disabled = disabled;
                btn.className = `join-item btn btn-sm ${active ? "btn-primary" : "btn-outline bg-base-100 border-base-300"}`;
                if (!disabled && !active) {
                    btn.addEventListener("click", () => {
                        currentPage = page;
                        applyFilters(false);
                        listEl.scrollIntoView({ behavior: "smooth", block: "start" });
                    });
                }
                return btn;
            };

            join.appendChild(makeBtn("Prev", Math.max(1, currentPage - 1), currentPage <= 1, false));
            for (let p = 1; p <= totalPages; p++) {
                join.appendChild(makeBtn(String(p), p, false, p === currentPage));
            }
            join.appendChild(makeBtn("Next", Math.min(totalPages, currentPage + 1), currentPage >= totalPages, false));
            paginationEl.appendChild(join);
        };

        const applyFilters = (resetPage = true) => {
            if (resetPage) currentPage = 1;
            const query = (searchInput ? searchInput.value : "").trim().toLowerCase();

            const activeGroups = groups.map(g => {
                const key = g.getAttribute("data-hf-filter-group");
                const mode = g.getAttribute("data-match-mode") || "exact";
                const checked = Array.from(g.querySelectorAll("[data-hf-filter-checkbox]:checked"))
                    .map(cb => cb.value.trim().toLowerCase());
                return { key, mode, checked };
            }).filter(g => g.checked.length > 0);

            const matched = items.filter(item => {
                const haystack = (item.getAttribute("data-search") || "").toLowerCase();
                if (query && !haystack.includes(query)) return false;

                for (const grp of activeGroups) {
                    const rawVal = (item.getAttribute(`data-${grp.key}`) || "").toLowerCase();
                    if (grp.mode === "contains") {
                        const tokens = rawVal.split(",").map(t => t.trim()).filter(Boolean);
                        if (!grp.checked.some(c => tokens.includes(c) || rawVal.includes(c))) return false;
                    } else if (grp.mode === "min") {
                        const numVal = Number(rawVal || 0);
                        const minRequired = Math.min(...grp.checked.map(c => Number(c || 0)));
                        if (numVal < minRequired) return false;
                    } else {
                        if (!grp.checked.includes(rawVal)) return false;
                    }
                }
                return true;
            });

            if (countEl) countEl.textContent = String(matched.length);
            if (emptyEl) emptyEl.classList.toggle("hidden", matched.length > 0);

            items.forEach(it => it.classList.add("hidden"));

            if (pageSize > 0) {
                const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;
                const start = (currentPage - 1) * pageSize;
                matched.slice(start, start + pageSize).forEach(it => it.classList.remove("hidden"));
                renderPagination(totalPages);
            } else {
                matched.forEach(it => it.classList.remove("hidden"));
            }
        };

        if (searchInput) {
            searchInput.addEventListener("input", () => applyFilters(true));
        }

        checkboxes.forEach(cb => {
            cb.addEventListener("change", () => applyFilters(true));
        });

        if (clearBtn) {
            clearBtn.addEventListener("click", () => {
                if (searchInput) searchInput.value = "";
                checkboxes.forEach(cb => { cb.checked = false; });
                applyFilters(true);
            });
        }

        applyFilters(true);
    });

    // Trello/Kanban drag-and-drop Recruitment Pipeline
    const kanbanRoot = document.getElementById("hf-kanban-root");
    if (kanbanRoot) {
        const updateUrl = kanbanRoot.getAttribute("data-update-url");
        const tokenInput = document.querySelector("#hf-kanban-token-form input[name='__RequestVerificationToken']");
        const searchInput = document.getElementById("hf-kanban-search");
        const matchLabel = document.getElementById("hf-kanban-match-label");
        const totalEl = document.getElementById("hf-kanban-total");
        let minMatch = 0;
        let draggedCard = null;

        const refreshKanbanCounts = () => {
            let totalVisible = 0;
            kanbanRoot.querySelectorAll("[data-stage-col]").forEach(col => {
                const dropzone = col.querySelector("[data-stage-dropzone]");
                const countBadge = col.querySelector("[data-stage-count]");
                const emptyBox = col.querySelector("[data-stage-empty]");
                const visibleCards = dropzone
                    ? Array.from(dropzone.querySelectorAll("[data-hf-kanban-card]:not(.hidden)"))
                    : [];
                totalVisible += visibleCards.length;
                if (countBadge) countBadge.textContent = String(visibleCards.length);
                if (emptyBox) emptyBox.classList.toggle("hidden", visibleCards.length > 0);
            });
            if (totalEl) totalEl.textContent = String(totalVisible);
        };

        const filterKanban = () => {
            const q = (searchInput ? searchInput.value : "").trim().toLowerCase();
            kanbanRoot.querySelectorAll("[data-hf-kanban-card]").forEach(card => {
                const text = (card.getAttribute("data-search") || "").toLowerCase();
                const score = Number(card.getAttribute("data-match") || 0);
                const show = (!q || text.includes(q)) && score >= minMatch;
                card.classList.toggle("hidden", !show);
            });
            refreshKanbanCounts();
        };

        const moveCardToStage = async (card, targetStage) => {
            if (!card || !targetStage) return;
            const currentStage = card.getAttribute("data-stage");
            if (currentStage === targetStage) return;

            const appId = card.getAttribute("data-app-id");
            const targetZone = kanbanRoot.querySelector(`[data-stage-dropzone="${targetStage}"]`);
            if (!targetZone) return;

            const prevZone = card.parentElement;
            const prevEmpty = targetZone.querySelector("[data-stage-empty]");
            targetZone.insertBefore(card, prevEmpty);
            card.setAttribute("data-stage", targetStage);
            card.querySelectorAll("[data-hf-kanban-move]").forEach(b => {
                b.classList.toggle("active", b.getAttribute("data-target-stage") === targetStage);
            });
            refreshKanbanCounts();

            try {
                const body = new URLSearchParams();
                body.append("applicationId", appId);
                body.append("newStage", targetStage);
                if (tokenInput) body.append("__RequestVerificationToken", tokenInput.value);

                const res = await fetch(updateUrl, {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded" },
                    body: body.toString(),
                    credentials: "same-origin"
                });

                if (!res.ok) throw new Error("Failed to update stage");
                showToast(`Candidate moved to ${targetStage}.`);
            } catch {
                if (prevZone) {
                    const origEmpty = prevZone.querySelector("[data-stage-empty]");
                    prevZone.insertBefore(card, origEmpty);
                }
                card.setAttribute("data-stage", currentStage);
                card.querySelectorAll("[data-hf-kanban-move]").forEach(b => {
                    b.classList.toggle("active", b.getAttribute("data-target-stage") === currentStage);
                });
                refreshKanbanCounts();
                showToast("Could not update stage. Please try again.", true);
            }
        };

        kanbanRoot.addEventListener("dragstart", event => {
            const card = event.target.closest("[data-hf-kanban-card]");
            if (!card) return;
            draggedCard = card;
            card.classList.add("is-dragging");
            if (event.dataTransfer) {
                event.dataTransfer.effectAllowed = "move";
                event.dataTransfer.setData("text/plain", card.getAttribute("data-app-id") || "");
            }
        });

        kanbanRoot.addEventListener("dragend", () => {
            if (draggedCard) {
                draggedCard.classList.remove("is-dragging");
                draggedCard = null;
            }
            kanbanRoot.querySelectorAll(".is-drag-over").forEach(z => z.classList.remove("is-drag-over"));
        });

        kanbanRoot.querySelectorAll("[data-stage-dropzone]").forEach(zone => {
            zone.addEventListener("dragover", event => {
                if (!draggedCard) return;
                event.preventDefault();
                zone.classList.add("is-drag-over");
            });

            zone.addEventListener("dragleave", event => {
                if (!zone.contains(event.relatedTarget)) {
                    zone.classList.remove("is-drag-over");
                }
            });

            zone.addEventListener("drop", event => {
                event.preventDefault();
                zone.classList.remove("is-drag-over");
                if (!draggedCard) return;
                const targetStage = zone.getAttribute("data-stage-dropzone");
                moveCardToStage(draggedCard, targetStage);
            });
        });

        kanbanRoot.addEventListener("click", event => {
            const moveBtn = event.target.closest("[data-hf-kanban-move]");
            if (moveBtn) {
                const appId = moveBtn.getAttribute("data-app-id");
                const targetStage = moveBtn.getAttribute("data-target-stage");
                const card = kanbanRoot.querySelector(`[data-hf-kanban-card][data-app-id="${appId}"]`);
                moveCardToStage(card, targetStage);
                if (document.activeElement) document.activeElement.blur();
                return;
            }

            const matchBtn = event.target.closest("[data-hf-kanban-min-match]");
            if (matchBtn) {
                minMatch = Number(matchBtn.getAttribute("data-hf-kanban-min-match") || 0);
                if (matchLabel) matchLabel.textContent = matchBtn.getAttribute("data-label") || "Match Score";
                filterKanban();
                if (document.activeElement) document.activeElement.blur();
            }
        });

        if (searchInput) {
            searchInput.addEventListener("input", filterKanban);
        }
    }

    // Mobile Workspace Sidebar toggle
    const sidebarDrawer = document.getElementById("hf-workspace-sidebar");
    const sidebarBackdrop = document.getElementById("hf-workspace-sidebar-backdrop");
    document.addEventListener("click", event => {
        if (event.target.closest("[data-hf-sidebar-open]")) {
            if (sidebarDrawer) sidebarDrawer.classList.remove("-translate-x-full");
            if (sidebarBackdrop) sidebarBackdrop.classList.remove("hidden");
        }
        if (event.target.closest("[data-hf-sidebar-close]")) {
            if (sidebarDrawer) sidebarDrawer.classList.add("-translate-x-full");
            if (sidebarBackdrop) sidebarBackdrop.classList.add("hidden");
        }
    });

    // Reusable Searchable Select Dropdown (Single & Multi, Form & Toolbar Filter modes)
    const searchSelects = Array.from(document.querySelectorAll("[data-hf-search-select]"));
    const closeAllSearchSelects = except => {
        searchSelects.forEach(root => {
            if (root === except) return;
            const menu = root.querySelector("[data-hf-ss-menu]");
            const trigger = root.querySelector("[data-hf-ss-trigger]");
            const chevron = root.querySelector("[data-hf-ss-chevron]");
            if (menu) menu.classList.add("hidden");
            if (trigger) trigger.setAttribute("aria-expanded", "false");
            if (chevron) chevron.classList.remove("rotate-180");
        });
    };

    searchSelects.forEach(root => {
        const inputName = root.getAttribute("data-input-name") || "";
        const isMulti = root.getAttribute("data-multi") === "true";
        const isCompact = root.getAttribute("data-compact") === "true";
        const placeholder = root.getAttribute("data-placeholder") || "Select...";
        const trigger = root.querySelector("[data-hf-ss-trigger]");
        const chevron = root.querySelector("[data-hf-ss-chevron]");
        const menu = root.querySelector("[data-hf-ss-menu]");
        const searchInput = root.querySelector("[data-hf-ss-search]");
        const inputsWrap = root.querySelector("[data-hf-ss-inputs]");
        const chipsWrap = root.querySelector("[data-hf-ss-chips]");
        const labelEl = root.querySelector("[data-hf-ss-label]");
        const clearBtn = root.querySelector("[data-hf-ss-clear]");
        const emptyMsg = root.querySelector("[data-hf-ss-empty]");
        const options = Array.from(root.querySelectorAll("[data-hf-ss-option]"));

        const labelByValue = new Map();
        options.forEach(opt => {
            labelByValue.set(opt.getAttribute("data-ss-value") || "", opt.getAttribute("data-ss-label") || "");
        });

        const selected = new Set();
        if (inputsWrap) {
            Array.from(inputsWrap.querySelectorAll("input[type='hidden']")).forEach(el => {
                if (el.value !== "") selected.add(el.value);
            });
        } else {
            options.forEach(opt => {
                if (opt.getAttribute("aria-pressed") === "true") {
                    const val = opt.getAttribute("data-ss-value") || "";
                    if (val !== "") selected.add(val);
                }
            });
        }

        const emitChange = () => {
            root.dispatchEvent(new CustomEvent("hf:filter-change", {
                bubbles: true,
                detail: {
                    group: root.getAttribute("data-filter-group") || "",
                    mode: root.getAttribute("data-match-mode") || "exact",
                    values: Array.from(selected)
                }
            }));
        };

        const syncState = (shouldEmit = false) => {
            if (inputsWrap && inputName) {
                inputsWrap.innerHTML = "";
                if (isMulti) {
                    selected.forEach(val => {
                        const input = document.createElement("input");
                        input.type = "hidden";
                        input.name = inputName;
                        input.value = val;
                        inputsWrap.appendChild(input);
                    });
                } else {
                    const input = document.createElement("input");
                    input.type = "hidden";
                    input.name = inputName;
                    input.value = selected.size > 0 ? Array.from(selected)[0] : "";
                    inputsWrap.appendChild(input);
                }
            }

            if (chipsWrap && !isCompact && isMulti) {
                chipsWrap.innerHTML = "";
                selected.forEach(val => {
                    const lbl = labelByValue.get(val) || val;
                    const chip = document.createElement("span");
                    chip.className = "badge badge-sm badge-soft badge-primary gap-1 py-2 font-medium";
                    chip.setAttribute("data-ss-chip", val);
                    const txt = document.createElement("span");
                    txt.textContent = lbl;
                    const rm = document.createElement("button");
                    rm.type = "button";
                    rm.setAttribute("data-hf-ss-remove", val);
                    rm.className = "hover:opacity-70 font-bold leading-none ml-0.5 cursor-pointer";
                    rm.setAttribute("aria-label", `Remove ${lbl}`);
                    rm.innerHTML = "&times;";
                    chip.appendChild(txt);
                    chip.appendChild(rm);
                    chipsWrap.appendChild(chip);
                });
            }

            const hasSel = selected.size > 0;
            if (labelEl) {
                if (isCompact) {
                    if (hasSel) {
                        labelEl.textContent = isMulti
                            ? `${placeholder} (${selected.size})`
                            : (labelByValue.get(Array.from(selected)[0]) || placeholder);
                    } else {
                        labelEl.textContent = placeholder;
                    }
                    labelEl.classList.remove("hidden");
                } else if (isMulti) {
                    labelEl.classList.toggle("hidden", hasSel);
                } else {
                    labelEl.textContent = hasSel ? (labelByValue.get(Array.from(selected)[0]) || placeholder) : placeholder;
                    labelEl.classList.toggle("text-ink", hasSel);
                    labelEl.classList.toggle("text-ink-muted", !hasSel);
                }
            }

            if (trigger && isCompact) {
                trigger.classList.toggle("border-primary", hasSel);
                trigger.classList.toggle("text-primary", hasSel);
                trigger.classList.toggle("bg-[var(--hf-primary-soft)]", hasSel);
                trigger.classList.toggle("border-base-300", !hasSel);
                trigger.classList.toggle("bg-base-100", !hasSel);
                trigger.classList.toggle("text-ink-secondary", !hasSel);
            }

            if (clearBtn) {
                clearBtn.classList.toggle("hidden", !hasSel);
            }

            options.forEach(opt => {
                const val = opt.getAttribute("data-ss-value") || "";
                const isSel = selected.has(val);
                const checkBox = opt.querySelector("[data-hf-ss-check]");
                const checkSvg = checkBox ? checkBox.querySelector("svg") : null;
                opt.setAttribute("aria-pressed", isSel ? "true" : "false");
                if (checkBox) {
                    checkBox.classList.toggle("bg-primary", isSel);
                    checkBox.classList.toggle("border-primary", isSel);
                    checkBox.classList.toggle("text-primary-content", isSel);
                    checkBox.classList.toggle("border-base-300", !isSel);
                    checkBox.classList.toggle("bg-base-100", !isSel);
                }
                if (checkSvg) {
                    checkSvg.classList.toggle("hidden", !isSel);
                }
            });

            if (shouldEmit) emitChange();
        };

        const applyOptionFilter = () => {
            const q = (searchInput ? searchInput.value : "").trim().toLowerCase();
            let visible = 0;
            options.forEach(opt => {
                const lbl = (opt.getAttribute("data-ss-label") || "").toLowerCase();
                const cat = (opt.getAttribute("data-ss-category") || "").toLowerCase();
                const show = !q || lbl.includes(q) || cat.includes(q);
                opt.classList.toggle("hidden", !show);
                if (show) visible++;
            });
            if (emptyMsg) emptyMsg.classList.toggle("hidden", visible > 0);
        };

        const toggleMenu = forceOpen => {
            if (!menu || !trigger) return;
            const shouldOpen = typeof forceOpen === "boolean" ? forceOpen : menu.classList.contains("hidden");
            if (shouldOpen) {
                closeAllSearchSelects(root);
                if (typeof closeAllSkillMenus === "function") closeAllSkillMenus(null);
                menu.classList.remove("hidden");
                trigger.setAttribute("aria-expanded", "true");
                if (chevron) chevron.classList.add("rotate-180");
                if (searchInput) setTimeout(() => searchInput.focus(), 10);
            } else {
                menu.classList.add("hidden");
                trigger.setAttribute("aria-expanded", "false");
                if (chevron) chevron.classList.remove("rotate-180");
            }
        };

        root._hfClearSearchSelect = () => {
            selected.clear();
            if (searchInput) searchInput.value = "";
            applyOptionFilter();
            syncState(false);
        };

        root._hfGetSelectedValues = () => Array.from(selected);

        if (trigger) {
            trigger.addEventListener("click", event => {
                if (event.target.closest("[data-hf-ss-remove]")) return;
                toggleMenu();
            });
            trigger.addEventListener("keydown", event => {
                if (event.key === "Enter" || event.key === " ") {
                    event.preventDefault();
                    toggleMenu();
                }
            });
        }

        if (searchInput) {
            searchInput.addEventListener("input", applyOptionFilter);
            searchInput.addEventListener("keydown", event => {
                if (event.key === "Enter") event.preventDefault();
            });
        }

        root.addEventListener("click", event => {
            const rmBtn = event.target.closest("[data-hf-ss-remove]");
            if (rmBtn) {
                event.stopPropagation();
                selected.delete(rmBtn.getAttribute("data-hf-ss-remove") || "");
                syncState(true);
                return;
            }

            const optBtn = event.target.closest("[data-hf-ss-option]");
            if (optBtn) {
                const val = optBtn.getAttribute("data-ss-value") || "";
                if (isMulti) {
                    if (selected.has(val)) selected.delete(val);
                    else selected.add(val);
                    syncState(true);
                } else {
                    if (selected.has(val) && !inputName) {
                        selected.clear();
                    } else {
                        selected.clear();
                        selected.add(val);
                    }
                    syncState(true);
                    toggleMenu(false);
                }
            }
        });

        if (clearBtn) {
            clearBtn.addEventListener("click", () => {
                selected.clear();
                syncState(true);
            });
        }

        syncState(false);
        applyOptionFilter();
    });

    if (searchSelects.length > 0) {
        document.addEventListener("click", event => {
            if (!event.target.closest("[data-hf-search-select]")) {
                closeAllSearchSelects(null);
            }
        });
        document.addEventListener("keydown", event => {
            if (event.key === "Escape") {
                closeAllSearchSelects(null);
            }
        });
    }

    // Segmented Tabs Switcher (Details | Candidates | HM Pipeline Board, etc.)
    document.querySelectorAll("[data-hf-seg-tabs-root]").forEach(root => {
        const tabs = Array.from(root.querySelectorAll("[data-hf-seg-tab]"));
        const panels = Array.from(root.querySelectorAll("[data-hf-seg-panel]"));

        const activateTab = targetKey => {
            tabs.forEach(t => {
                const active = t.getAttribute("data-hf-seg-tab") === targetKey;
                t.classList.toggle("is-active", active);
                t.setAttribute("aria-selected", active ? "true" : "false");
            });
            panels.forEach(p => {
                const active = p.getAttribute("data-hf-seg-panel") === targetKey;
                p.classList.toggle("hidden", !active);
            });
        };

        tabs.forEach(tab => {
            tab.addEventListener("click", () => {
                const key = tab.getAttribute("data-hf-seg-tab");
                if (key) activateTab(key);
            });
        });
    });

    // Unified Horizontal Toolbar Controller (Search + SearchSelect filters + Stage sub-tabs + Sort + View toggle + Pagination)
    document.querySelectorAll("[data-hf-toolbar-root]").forEach(root => {
        const searchInput = root.querySelector("[data-hf-toolbar-search]");
        const sortSelect = root.querySelector("[data-hf-toolbar-sort]");
        const resetBtn = root.querySelector("[data-hf-toolbar-reset]");
        const filterSelects = Array.from(root.querySelectorAll("[data-hf-search-select][data-filter-group]"));
        const stageTabs = Array.from(root.querySelectorAll("[data-hf-stage-tab]"));
        const viewToggles = Array.from(root.querySelectorAll("[data-hf-view-toggle]"));
        const viewPanels = Array.from(root.querySelectorAll("[data-hf-view-panel]"));
        const listContainer = root.querySelector("[data-hf-toolbar-list]");
        const emptyEl = root.querySelector("[data-hf-toolbar-empty]");
        const countEls = Array.from(root.querySelectorAll("[data-hf-toolbar-count]"));
        const paginationEl = root.querySelector("[data-hf-toolbar-pagination]");
        const pageSize = Number(root.getAttribute("data-page-size") || 0);
        const kanbanBoard = root.querySelector("[data-hf-kanban-board]");

        let activeStage = "";
        let currentPage = 1;

        const matchesFilters = (el, query, activeDropdowns, includeStage = true) => {
            const haystack = (el.getAttribute("data-search") || "").toLowerCase();
            if (query && !haystack.includes(query)) return false;

            if (includeStage && activeStage) {
                const stVal = (el.getAttribute("data-stage") || "").toLowerCase();
                if (stVal !== activeStage.toLowerCase()) return false;
            }

            for (const grp of activeDropdowns) {
                const rawVal = (el.getAttribute(`data-${grp.key}`) || "").toLowerCase();
                if (grp.mode === "contains") {
                    const tokens = rawVal.split(",").map(t => t.trim()).filter(Boolean);
                    if (!grp.values.some(v => tokens.includes(v) || rawVal.includes(v))) return false;
                } else if (grp.mode === "min") {
                    const num = Number(rawVal || 0);
                    const minReq = Math.min(...grp.values.map(v => Number(v || 0)));
                    if (num < minReq) return false;
                } else {
                    if (!grp.values.includes(rawVal)) return false;
                }
            }
            return true;
        };

        const compareItems = (a, b, sortKey) => {
            if (!sortKey) return 0;
            const [field, dir] = sortKey.split("-");
            const mult = dir === "asc" ? 1 : -1;
            const av = a.getAttribute(`data-sort-${field}`) || "";
            const bv = b.getAttribute(`data-sort-${field}`) || "";
            if (field === "name" || field === "title") {
                return av.localeCompare(bv) * mult;
            }
            return (Number(av || 0) - Number(bv || 0)) * mult;
        };

        const renderPagination = totalPages => {
            if (!paginationEl || pageSize <= 0) return;
            paginationEl.innerHTML = "";
            if (totalPages <= 1) return;

            const makeBtn = (label, page, disabled, active, isWide = false) => {
                const btn = document.createElement("button");
                btn.type = "button";
                btn.innerHTML = label;
                btn.disabled = disabled;
                btn.className = `btn btn-xs ${isWide ? "px-2.5" : "w-7 h-7 min-h-7 p-0"} rounded-md border ${
                    active
                        ? "border-primary bg-[var(--hf-primary-soft)] text-primary font-semibold"
                        : "border-base-300 bg-base-100 text-ink-secondary hover:text-ink"
                } ${disabled ? "opacity-40 cursor-not-allowed" : "cursor-pointer"}`;
                if (!disabled && !active) {
                    btn.addEventListener("click", () => {
                        currentPage = page;
                        applyAll(false);
                    });
                }
                return btn;
            };

            const wrap = document.createElement("div");
            wrap.className = "flex items-center justify-center gap-1.5 flex-wrap";
            wrap.appendChild(makeBtn("&larr; Previous", Math.max(1, currentPage - 1), currentPage <= 1, false, true));
            wrap.appendChild(makeBtn("&laquo;", 1, currentPage <= 1, false));

            const windowStart = Math.max(1, currentPage - 2);
            const windowEnd = Math.min(totalPages, currentPage + 2);
            if (windowStart > 1) {
                wrap.appendChild(makeBtn("1", 1, false, currentPage === 1));
                if (windowStart > 2) {
                    const dots = document.createElement("span");
                    dots.className = "px-1 text-xs text-ink-muted";
                    dots.textContent = "...";
                    wrap.appendChild(dots);
                }
            }
            for (let p = windowStart; p <= windowEnd; p++) {
                wrap.appendChild(makeBtn(String(p), p, false, p === currentPage));
            }
            if (windowEnd < totalPages) {
                if (windowEnd < totalPages - 1) {
                    const dots = document.createElement("span");
                    dots.className = "px-1 text-xs text-ink-muted";
                    dots.textContent = "...";
                    wrap.appendChild(dots);
                }
                wrap.appendChild(makeBtn(String(totalPages), totalPages, false, currentPage === totalPages));
            }

            wrap.appendChild(makeBtn("&raquo;", totalPages, currentPage >= totalPages, false));
            wrap.appendChild(makeBtn("Next &rarr;", Math.min(totalPages, currentPage + 1), currentPage >= totalPages, false, true));
            paginationEl.appendChild(wrap);
        };

        const applyAll = (resetPage = true) => {
            if (resetPage) currentPage = 1;
            const query = (searchInput ? searchInput.value : "").trim().toLowerCase();
            const sortKey = sortSelect ? sortSelect.value : "";

            const activeDropdowns = filterSelects.map(sel => ({
                key: sel.getAttribute("data-filter-group") || "",
                mode: sel.getAttribute("data-match-mode") || "exact",
                values: (typeof sel._hfGetSelectedValues === "function" ? sel._hfGetSelectedValues() : [])
                    .map(v => v.trim().toLowerCase())
                    .filter(Boolean)
            })).filter(g => g.key && g.values.length > 0);

            if (listContainer) {
                const allItems = Array.from(listContainer.querySelectorAll("[data-hf-toolbar-item]"));
                const stageCounts = {};
                let baseMatchCount = 0;

                allItems.forEach(item => {
                    if (matchesFilters(item, query, activeDropdowns, false)) {
                        baseMatchCount++;
                        const st = (item.getAttribute("data-stage") || "").toLowerCase();
                        if (st) stageCounts[st] = (stageCounts[st] || 0) + 1;
                    }
                });

                stageTabs.forEach(tab => {
                    const tabStage = (tab.getAttribute("data-hf-stage-tab") || "").toLowerCase();
                    const badge = tab.querySelector("[data-hf-stage-tab-count]");
                    if (badge) {
                        badge.textContent = String(tabStage ? (stageCounts[tabStage] || 0) : baseMatchCount);
                    }
                });

                const matched = allItems.filter(item => matchesFilters(item, query, activeDropdowns, true));
                if (sortKey) {
                    matched.sort((a, b) => compareItems(a, b, sortKey));
                    matched.forEach(el => listContainer.appendChild(el));
                }

                allItems.forEach(el => el.classList.add("hidden"));

                if (pageSize > 0) {
                    const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                    if (currentPage > totalPages) currentPage = totalPages;
                    const start = (currentPage - 1) * pageSize;
                    matched.slice(start, start + pageSize).forEach(el => el.classList.remove("hidden"));
                    renderPagination(totalPages);
                } else {
                    matched.forEach(el => el.classList.remove("hidden"));
                }

                if (emptyEl) emptyEl.classList.toggle("hidden", matched.length > 0);
                countEls.forEach(el => { el.textContent = String(matched.length); });
            }

            if (kanbanBoard) {
                const kCards = Array.from(kanbanBoard.querySelectorAll("[data-hf-kanban-card]"));
                let kVisible = 0;
                kCards.forEach(card => {
                    const show = matchesFilters(card, query, activeDropdowns, false);
                    card.classList.toggle("hidden", !show);
                    if (show) kVisible++;
                });

                kanbanBoard.querySelectorAll("[data-stage-col]").forEach(col => {
                    const dz = col.querySelector("[data-stage-dropzone]");
                    if (!dz) return;
                    if (sortKey) {
                        const cardsInCol = Array.from(dz.querySelectorAll("[data-hf-kanban-card]"));
                        const emptyBox = dz.querySelector("[data-stage-empty]");
                        cardsInCol.sort((a, b) => compareItems(a, b, sortKey));
                        cardsInCol.forEach(c => dz.insertBefore(c, emptyBox));
                    }
                    const vis = dz.querySelectorAll("[data-hf-kanban-card]:not(.hidden)").length;
                    const badge = col.querySelector("[data-stage-count]");
                    const emptyBox = col.querySelector("[data-stage-empty]");
                    if (badge) badge.textContent = String(vis);
                    if (emptyBox) emptyBox.classList.toggle("hidden", vis > 0);
                });

                if (!listContainer) {
                    countEls.forEach(el => { el.textContent = String(kVisible); });
                }
            }
        };

        const setView = targetView => {
            viewToggles.forEach(btn => {
                const active = btn.getAttribute("data-hf-view-toggle") === targetView;
                btn.classList.toggle("is-active", active);
            });
            viewPanels.forEach(panel => {
                const active = panel.getAttribute("data-hf-view-panel") === targetView;
                panel.classList.toggle("hidden", !active);
            });
        };

        if (searchInput) searchInput.addEventListener("input", () => applyAll(true));
        if (sortSelect) sortSelect.addEventListener("change", () => applyAll(true));

        root.addEventListener("hf:filter-change", () => applyAll(true));

        stageTabs.forEach(tab => {
            tab.addEventListener("click", () => {
                activeStage = tab.getAttribute("data-hf-stage-tab") || "";
                stageTabs.forEach(t => t.classList.toggle("is-active", t === tab));
                applyAll(true);
            });
        });

        viewToggles.forEach(btn => {
            btn.addEventListener("click", () => {
                const v = btn.getAttribute("data-hf-view-toggle");
                if (v) setView(v);
            });
        });

        if (resetBtn) {
            resetBtn.addEventListener("click", () => {
                if (searchInput) searchInput.value = "";
                if (sortSelect && sortSelect.options.length > 0) sortSelect.selectedIndex = 0;
                activeStage = "";
                stageTabs.forEach((t, idx) => t.classList.toggle("is-active", idx === 0));
                filterSelects.forEach(sel => {
                    if (typeof sel._hfClearSearchSelect === "function") sel._hfClearSearchSelect();
                });
                applyAll(true);
            });
        }

        applyAll(true);
    });
});
