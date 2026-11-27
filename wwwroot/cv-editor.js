for (const collection of document.querySelectorAll("[data-cv-collection]")) {
    const prototype = collection.querySelector("[data-cv-row][disabled]");
    const add = collection.querySelector("[data-cv-add]");

    function renumber() {
        const rows = collection.querySelectorAll("[data-cv-row]:not([disabled])");
        for (const [index, row] of [...rows, prototype].entries()) {
            for (const element of row.querySelectorAll("[name], [id], [for]")) {
                for (const attribute of ["name", "id", "for"]) {
                    const value = element.getAttribute(attribute);
                    if (value) element.setAttribute(attribute, value.replace(/\[\d+\]|_\d+__/g,
                        match => match.startsWith("[") ? "[" + index + "]" : "_" + index + "__"));
                }
            }
        }
    }

    add.addEventListener("click", () => {
        const row = prototype.cloneNode(true);
        row.hidden = false;
        row.disabled = false;
        const identity = row.querySelector('input[type="hidden"][name$=".Id"]');
        if (identity) identity.value = "00000000-0000-0000-0000-000000000000";
        prototype.before(row);
        renumber();
        row.querySelector("input:not([type=hidden])")?.focus();
    });

    collection.addEventListener("click", event => {
        if (!event.target.closest("[data-cv-remove]")) return;
        event.target.closest("[data-cv-row]").remove();
        renumber();
        add.focus();
    });
}
