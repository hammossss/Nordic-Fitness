
(function () {
    const btn = document.querySelector("[data-theme-toggle]");
    const key = "nf_theme";

    function apply(theme) {
        document.body.classList.toggle("theme-light", theme === "light");
        if (btn) btn.setAttribute("aria-pressed", theme === "light" ? "true" : "false");
    }

    apply(localStorage.getItem(key) || "dark");

    if (btn) {
        btn.addEventListener("click", function () {
            const next = document.body.classList.contains("theme-light") ? "dark" : "light";
            localStorage.setItem(key, next);
            apply(next);
        });
    }
})();
