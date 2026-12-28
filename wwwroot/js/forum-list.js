(() => {
  const filterGroup = document.querySelector("[data-forum-filter-group]");
  const resultCount = document.querySelector("#forum-result-count");
  const rows = [...document.querySelectorAll("[data-forum-category]")];

  if (!filterGroup || !resultCount || rows.length === 0) {
    console.error("La page des forums ne contient pas les éléments requis pour filtrer la liste.");
    return;
  }

  const buttons = [...filterGroup.querySelectorAll("[data-forum-filter]")];

  function applyFilter(category) {
    let visibleCount = 0;

    for (const row of rows) {
      const isVisible = category === "all" || row.dataset.forumCategory === category;
      row.hidden = !isVisible;
      if (isVisible) visibleCount += 1;
    }

    for (const button of buttons) {
      const isActive = button.dataset.forumFilter === category;
      button.classList.toggle("is-active", isActive);
      button.setAttribute("aria-pressed", String(isActive));
    }

    resultCount.textContent = `${visibleCount} forum${visibleCount === 1 ? "" : "s"} affiché${visibleCount === 1 ? "" : "s"}`;
  }

  for (const button of buttons) {
    button.addEventListener("click", () => applyFilter(button.dataset.forumFilter));
  }

  applyFilter("all");
})();
