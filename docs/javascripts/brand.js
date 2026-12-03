/* glennwatson.net: dark scheme by default. */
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

    // The brand colours key on data-gw-scheme, which the head script sets before the first paint.
    // Mirror the theme's toggle onto it so switching between light and dark still works.
    var root = document.documentElement;
    var body = document.body;
    body.setAttribute("data-md-color-scheme", root.getAttribute("data-gw-scheme") || "slate");
    // Show the header title as "Glenn Watson / Page", like GitHub's owner / repository breadcrumb.
    // The theme renders "Page - Glenn Watson"; the home page shows the name alone.
    var topic = document.querySelector(".md-header__topic .md-ellipsis");
    if (topic) {
        var siteName = "Glenn Watson";
        var text = topic.textContent.replace(/\s+/g, " ").trim();
        var suffix = " - " + siteName;
        var pageName = text.slice(-suffix.length) === suffix ? text.slice(0, -suffix.length) : "";
        var brand = document.createElement("span");
        brand.className = "gw-brand";
        brand.textContent = siteName;
        topic.textContent = "";
        topic.appendChild(brand);
        if (pageName && pageName !== "Home" && pageName !== siteName) {
            var crumb = document.createElement("span");
            crumb.className = "gw-crumb";
            crumb.textContent = "/ " + pageName;
            topic.appendChild(crumb);
        }
    }

    new MutationObserver(function () {
        root.setAttribute("data-gw-scheme", body.getAttribute("data-md-color-scheme") || "slate");
    }).observe(body, { attributes: true, attributeFilter: ["data-md-color-scheme"] });
})();
