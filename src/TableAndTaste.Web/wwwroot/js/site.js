(function () {
    "use strict";

    const root = document.documentElement;

    function applyTheme(theme) {
        if (theme === "dark") {
            root.setAttribute("data-bs-theme", "dark");
        } else {
            root.removeAttribute("data-bs-theme");
        }
    }

    function storedTheme() {
        try {
            return window.localStorage.getItem("tt-theme");
        } catch {
            return null;
        }
    }

    function storeTheme(theme) {
        try {
            window.localStorage.setItem("tt-theme", theme);
        } catch {
            // Storage may be unavailable; the in-page toggle still works.
        }
    }

    function initTheme() {
        const saved = storedTheme();
        if (saved === "dark" || saved === "light") {
            applyTheme(saved);
        }

        document.querySelectorAll("[data-theme-toggle]").forEach(function (button) {
            button.addEventListener("click", function () {
                const next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
                applyTheme(next);
                storeTheme(next);
            });
        });
    }

    function initNav() {
        const nav = document.querySelector("[data-public-nav]");
        if (!nav) {
            return;
        }

        function update() {
            nav.classList.toggle("is-scrolled", window.scrollY > 24);
        }

        update();
        window.addEventListener("scroll", update, { passive: true });
    }

    function initPasswordToggles() {
        document.querySelectorAll("[data-password-toggle]").forEach(function (button) {
            const targetId = button.getAttribute("data-password-toggle");
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) {
                return;
            }

            const use = button.querySelector("use");
            button.addEventListener("click", function () {
                const showing = input.getAttribute("type") === "text";
                input.setAttribute("type", showing ? "password" : "text");
                button.setAttribute("aria-label", showing ? "Show password" : "Hide password");
                if (use) {
                    use.setAttribute("href", showing ? "#tt-icon-eye" : "#tt-icon-eye-off");
                }
            });
        });
    }

    function initDemoForms() {
        document.querySelectorAll("form[data-demo-form]").forEach(function (form) {
            form.addEventListener("submit", function (event) {
                event.preventDefault();
                const note = form.querySelector("[data-demo-note]");
                if (note) {
                    note.textContent = "This form is a UI prototype. No account is created or signed in.";
                }
            });
        });
    }

    function initPlaceholderLinks() {
        document.querySelectorAll('a[href="#"]').forEach(function (link) {
            link.addEventListener("click", function (event) {
                event.preventDefault();
            });
        });
    }

    function initReveal() {
        const items = document.querySelectorAll(".tt-reveal");
        if (!items.length) {
            return;
        }

        if (!("IntersectionObserver" in window) || window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
            items.forEach(function (item) {
                item.classList.add("is-visible");
            });
            return;
        }

        const observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12, rootMargin: "0px 0px -40px 0px" });

        items.forEach(function (item) {
            observer.observe(item);
        });
    }

    function initYears() {
        document.querySelectorAll("[data-current-year]").forEach(function (element) {
            element.textContent = String(new Date().getFullYear());
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        initTheme();
        initNav();
        initPasswordToggles();
        initDemoForms();
        initPlaceholderLinks();
        initReveal();
        initYears();
    });
})();
