(function () {
  document.querySelectorAll("[data-static-form]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
      event.preventDefault();
    });
  });

  document.querySelectorAll("[data-password-toggle]").forEach(function (button) {
    button.addEventListener("click", function () {
      var input = document.getElementById(button.dataset.passwordToggle);
      if (!input) {
        return;
      }

      var shouldShow = input.type === "password";
      input.type = shouldShow ? "text" : "password";
      button.setAttribute("aria-pressed", String(shouldShow));
      button.setAttribute(
        "aria-label",
        shouldShow ? "Masquer le mot de passe" : "Afficher le mot de passe"
      );
      button.textContent = shouldShow ? "Masquer" : "Afficher";
    });
  });
})();
