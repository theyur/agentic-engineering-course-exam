// Static SSR copy controls also work after enhanced navigation.
(function () {
    "use strict";

    window.addEventListener("pagehide", function () {
        // A restored history entry must not redisplay the one-time reveal.
        document.querySelector("[data-ht-mcp-reveal]")?.remove();
    });

    document.addEventListener("click", async function (event) {
        const button = event.target.closest?.("button[data-ht-copy]");
        const card = button?.closest("#mcp-access");
        if (!card) {
            return;
        }

        const field = document.getElementById(button.dataset.htCopy);
        const status = card.querySelector("[data-ht-copy-status]");
        if (!field || !card.contains(field) || !status) {
            return;
        }

        try {
            await navigator.clipboard.writeText(field.value);
            status.textContent = "Copied.";
        } catch {
            field.focus();
            field.select();
            status.textContent = "Copy the selected text.";
        }
    });
})();
