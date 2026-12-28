(function () {
  var list = document.getElementById("unread-list");
  var empty = document.getElementById("unread-empty");
  var count = document.getElementById("unread-count");
  var items = Array.from(document.querySelectorAll(".unread-item"));
  var markAllButton = document.getElementById("mark-all-read");
  var resetButton = document.getElementById("reset-unread");

  if (!list || !empty || !count || !markAllButton || !resetButton) {
    return;
  }

  function updateState() {
    var remaining = items.filter(function (item) {
      return !item.classList.contains("d-none");
    }).length;

    count.textContent = remaining + (remaining === 1
      ? " message d’exemple non lu"
      : " messages d’exemple non lus");
    list.classList.toggle("d-none", remaining === 0);
    empty.classList.toggle("d-none", remaining !== 0);
    markAllButton.disabled = remaining === 0;
  }

  document.querySelectorAll("[data-mark-read]").forEach(function (button) {
    button.addEventListener("click", function () {
      var item = button.closest(".unread-item");
      if (item) {
        item.classList.add("d-none");
        updateState();
      }
    });
  });

  markAllButton.addEventListener("click", function () {
    items.forEach(function (item) {
      item.classList.add("d-none");
    });
    updateState();
    empty.focus();
  });

  resetButton.addEventListener("click", function () {
    items.forEach(function (item) {
      item.classList.remove("d-none");
    });
    updateState();
    markAllButton.focus();
  });
})();
