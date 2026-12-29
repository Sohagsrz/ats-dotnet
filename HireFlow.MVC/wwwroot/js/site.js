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
});
