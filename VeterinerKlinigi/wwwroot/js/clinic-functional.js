'use strict';
document.addEventListener('submit', function (e) {
    const form = e.target;
    if (form instanceof HTMLFormElement && form.dataset.confirm && !window.confirm(form.dataset.confirm)) e.preventDefault();
});
// Randevu formu: canlı uygun saatler REST API üzerinden gelir; son kontrol sunucudadır.
document.querySelectorAll('[data-booking]').forEach(form => {
    const service = form.querySelector('[name=HizmetId]');
    const date = form.querySelector('[name=Tarih]');
    const vet = form.querySelector('[name=HekimId]');
    const time = form.querySelector('[name=Saat]');
    const pet = form.querySelector('[name=HayvanId]');
    const result = form.querySelector('[data-slots]');
    const info = form.querySelector('[data-slot-message]');
    const error = form.querySelector('[data-booking-error]');
    let version = 0;

    function clearPreviousError() {
        // Yalnızca önceki isteğin model düzeyindeki mesajını temizle.
        // Alan doğrulaması ve sunucudaki iş kuralları değişmez.
        if (!error) return;
        const list = error.querySelector('ul');
        if (list) list.replaceChildren();
        error.classList.remove('validation-summary-errors');
        error.classList.add('validation-summary-valid');
    }
    function resetSlots(message) {
        version++;
        clearPreviousError();
        result.replaceChildren();
        info.textContent = message;
    }
    const load = async () => {
        const requestVersion = ++version;
        clearPreviousError();
        result.replaceChildren();
        if (!service.value || !date.value) {
            info.textContent = 'Hizmet ve tarih seçiniz.';
            return;
        }
        info.textContent = 'Uygun saatler sorgulanıyor…';
        try {
            const response = await fetch('/api/klinik/uygun-saatler?' + new URLSearchParams({ hizmetId: service.value, tarih: date.value }), { headers: { Accept: 'application/json' } });
            if (!response.ok) throw new Error('Saatler getirilemedi.');
            const slots = await response.json();
            if (requestVersion !== version) return;
            info.textContent = slots.length ? `${slots.length} uygun saat bulundu. Bir saat seçiniz.` : 'Uygun saat bulunamadı. Hizmeti veya tarihi kontrol ediniz.';
            for (const s of slots) {
                const button = document.createElement('button');
                button.type = 'button';
                button.className = 'cf-btn secondary small';
                button.textContent = `${s.saat} · ${s.hekim} · ${s.sure} dk · ₺${s.ucret}`;
                button.addEventListener('click', () => {
                    vet.value = String(s.hekimId);
                    time.value = s.saat;
                    resetSlots('Seçilen saat: ' + s.saat + ' · ' + s.hekim + '. Değiştirmek için Uygun Saatleri Getir düğmesine basabilirsiniz.');
                    time.focus({ preventScroll: true });
                });
                result.append(button);
            }
        } catch {
            if (requestVersion === version) info.textContent = 'Uygun saatler alınamadı. Tarihi kontrol edin veya tekrar deneyin.';
        }
    };
    form.querySelector('[data-load-slots]').addEventListener('click', load);
    service.addEventListener('change', () => resetSlots('Yeni hizmet için uygun saatleri sorgulayın.'));
    date.addEventListener('change', () => resetSlots('Yeni tarih için uygun saatleri sorgulayın.'));
    vet.addEventListener('change', () => resetSlots('Hekim değişti. Uygun saatleri yeniden sorgulayabilirsiniz.'));
    pet.addEventListener('change', clearPreviousError);
    time.addEventListener('input', clearPreviousError);
    time.addEventListener('change', () => resetSlots(time.value ? 'Seçilen saat: ' + time.value : 'Bir saat seçiniz.'));
});
