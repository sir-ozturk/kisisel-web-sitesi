const cvDialog = document.querySelector("#cv-dialog");
for (const button of document.querySelectorAll("[data-cv]")) {
    button.addEventListener("click", () => cvDialog.showModal());
}
