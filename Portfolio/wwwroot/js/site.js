
(function () {
    if (!window.jQuery || !jQuery.validator) {
        return;
    }

    jQuery.validator.addMethod(
        "imageurls",
        function (value, element) {
            if (!value || !value.trim()) {
                return true;
            }

            const urls = value
                .split(/\r?\n/)
                .map(url => url.trim())
                .filter(url => url.length > 0);

            const pattern = /^https?:\/\/[^\s]+$/i;

            return urls.every(url => pattern.test(url));
        },
        "Every image URL must start with HTTP or HTTPS."
    );

    jQuery.validator.unobtrusive.adapters.addBool("imageurls");
})();
