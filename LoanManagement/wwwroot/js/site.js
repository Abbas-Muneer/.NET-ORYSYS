(() => {
    const flashMessages = document.querySelectorAll(".flash-message");
    if (flashMessages.length === 0) {
        return;
    }

    flashMessages.forEach((message) => {
        const closeButton = message.querySelector(".flash-close");
        if (closeButton) {
            closeButton.addEventListener("click", () => message.remove());
        }

        setTimeout(() => {
            message.classList.add("flash-hide");
            setTimeout(() => message.remove(), 280);
        }, 4000);
    });
})();
