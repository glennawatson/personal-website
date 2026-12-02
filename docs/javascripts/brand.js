/* glennwatson.net: dark scheme by default and a cursor spotlight on cards. */
(function () {
    "use strict";

    // The brand is dark first. The theme applies the stored scheme on DOMContentLoaded, so storing the
    // default before then makes the theme choose dark. A visitor's own choice from the toggle still wins.
    try {
        if (!localStorage.getItem("md-color-scheme")) {
            localStorage.setItem("md-color-scheme", "slate");
        }
    } catch (e) {
        // Storage is blocked, so the theme falls back to the visitor's system preference.
    }

    document.body.setAttribute("data-md-color-scheme", "slate");

    function trackSpotlight(event) {
        var card = event.target.closest(".gw-card");
        if (!card) {
            return;
        }

        var box = card.getBoundingClientRect();
        card.style.setProperty("--mx", (event.clientX - box.left) + "px");
        card.style.setProperty("--my", (event.clientY - box.top) + "px");
    }

    if (window.matchMedia && window.matchMedia("(hover: hover)").matches) {
        document.addEventListener("pointermove", trackSpotlight, { passive: true });
    }
})();
