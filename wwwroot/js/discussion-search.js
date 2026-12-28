(function () {
  var form = document.getElementById("discussion-search-form");
  var input = document.getElementById("discussion-search-input");
  var items = Array.from(document.querySelectorAll("[data-search-item]"));
  var summary = document.getElementById("search-summary");
  var results = document.getElementById("search-results");
  var empty = document.getElementById("search-empty");

  if (!form || !input || !summary || !results || !empty) {
    return;
  }

  function normalize(value) {
    return value
      .toLocaleLowerCase("fr")
      .normalize("NFD")
      .replace(/[\u0300-\u036f]/g, "");
  }

  form.addEventListener("submit", function (event) {
    event.preventDefault();
    var query = normalize(input.value.trim());
    var visibleCount = 0;

    items.forEach(function (item) {
      var searchableText = normalize(item.textContent + " " + (item.dataset.keywords || ""));
      var matches = query.length === 0 || searchableText.includes(query);
      item.classList.toggle("d-none", !matches);
      if (matches) {
        visibleCount += 1;
      }
    });

    summary.textContent = visibleCount + (visibleCount === 1
      ? " discussion d’exemple"
      : " discussions d’exemple");
    results.classList.toggle("d-none", visibleCount === 0);
    empty.classList.toggle("d-none", visibleCount !== 0);
  });
})();
