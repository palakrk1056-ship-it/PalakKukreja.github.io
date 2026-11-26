// Close the mobile navigation after a user selects a section.
document.querySelectorAll(".navbar-nav .nav-link").forEach(link => {
    link.addEventListener("click", () => {
        const nav = document.querySelector("#mainNav");
        if (nav && nav.classList.contains("show")) {
            bootstrap.Collapse.getOrCreateInstance(nav).hide();
        }
    });
});
