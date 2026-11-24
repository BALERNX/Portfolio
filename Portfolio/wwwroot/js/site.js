// Browser-side validation. Uses the same regular expressions as the server (data-regex).
document.querySelectorAll('[data-upper]').forEach(el =>
    el.addEventListener('input', () => { el.value = el.value.toUpperCase(); }));

document.querySelectorAll('form[data-validate]').forEach(form =>
    form.addEventListener('submit', e => {
        let bad = false;
        form.querySelectorAll('[data-regex]').forEach(el => {
            const p = el.dataset.regex;
            const re = new RegExp(p.replace('(?i)', ''), p.startsWith('(?i)') ? 'i' : '');
            const values = el.hasAttribute('data-lines')
                ? el.value.split(/\r?\n/).map(s => s.trim()).filter(Boolean)
                : (el.value.trim() ? [el.value.trim()] : []);
            const i = values.findIndex(v => !re.test(v));
            const box = el.parentElement.querySelector('.err');
            if (i >= 0) { bad = true; box.textContent = (el.hasAttribute('data-lines') ? `Line ${i + 1}: ` : '') + el.dataset.msg; }
            else box.textContent = '';
        });
        if (bad) e.preventDefault();
    }));
