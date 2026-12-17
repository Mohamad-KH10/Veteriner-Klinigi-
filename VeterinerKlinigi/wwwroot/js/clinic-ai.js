(() => {
    'use strict';
    const root = document.querySelector('#clinic-ai');
    if (!root) return;
    const log = root.querySelector('#ai-log'), form = root.querySelector('#ai-form'), message = root.querySelector('#ai-message'), consent = root.querySelector('#ai-consent'), send = root.querySelector('#ai-send'), reset = root.querySelector('#ai-reset');
    const token = form.querySelector('[name="__RequestVerificationToken"]').value;
    let history = [], busy = false, card = null;
    // Only a small Markdown subset: build DOM nodes, never insert model HTML.
    function inlineText(target, text) {
        for (const part of text.split(/(\*\*[^*\n]+\*\*)/g)) {
            if (part.startsWith('**') && part.endsWith('**') && part.length > 4) {
                const strong = document.createElement('strong'); strong.textContent = part.slice(2,-2); target.append(strong);
            } else target.append(document.createTextNode(part));
        }
    }
    function tableCells(line) {
        const value = line.trim();
        if (!value.startsWith('|') || !value.endsWith('|')) return null;
        return value.slice(1,-1).split('|').map(x => x.trim());
    }
    function renderAssistant(target, text) {
        const lines = text.replace(/\r\n/g,'\n').split('\n');
        let i = 0;
        while (i < lines.length) {
            const head = tableCells(lines[i]), rule = i + 1 < lines.length ? tableCells(lines[i+1]) : null;
            if (head && head.length >= 2 && head.length <= 8 && rule && rule.length === head.length && rule.every(x => /^:?-{3,}:?$/.test(x))) {
                const wrap = document.createElement('div'), table = document.createElement('table');
                wrap.className = 'ai-table-wrap'; table.className = 'ai-table';
                const tr = table.createTHead().insertRow();
                for (const label of head) { const th = document.createElement('th'); th.scope = 'col'; inlineText(th,label); tr.append(th); }
                const tbody = table.createTBody(); i += 2;
                while (i < lines.length) {
                    const cells = tableCells(lines[i]); if (!cells || cells.length !== head.length) break;
                    const row = tbody.insertRow(); for (const cell of cells) inlineText(row.insertCell(),cell); i++;
                }
                wrap.append(table); target.append(wrap); target.classList.add('has-table'); continue;
            }
            if (lines[i].trim()) { const paragraph = document.createElement('p'); inlineText(paragraph,lines[i]); target.append(paragraph); }
            i++;
        }
    }
    function bubble(role, text, remember = true) {
        const el = document.createElement('div'); el.className = 'ai-bubble ' + role; if (role === 'assistant') renderAssistant(el,text); else el.textContent = text; log.append(el); log.scrollTop = log.scrollHeight;
        if (remember && (role === 'user' || role === 'assistant')) history.push({ role, content: text.slice(0,1500) });
        return el;
    }
    function clearCard() { if (card) { card.remove(); card = null; } }
    function setBusy(value) { busy = value; send.disabled = value; reset.disabled = value; }
    function start() { clearCard(); history = []; log.replaceChildren(); bubble('assistant','Merhaba! Klinik hizmetleri, aşı kayıtları ve randevular konusunda size yardımcı olabilirim.',false); }
    async function post(url, data) {
        const res = await fetch(url, { method:'POST', credentials:'same-origin', headers:{'Content-Type':'application/json','RequestVerificationToken':token}, body:JSON.stringify(data) });
        if (res.redirected || !res.headers.get('content-type')?.includes('application/json')) throw new Error('Oturumunuzu ve bağlantınızı kontrol edin.');
        return await res.json();
    }
    function showBooking(booking) {
        clearCard(); card = document.createElement('section'); card.className = 'ai-booking';
        const title = document.createElement('strong'); title.textContent = 'Randevu onayı';
        const info = document.createElement('p'); info.textContent = booking.summary;
        const actions = document.createElement('div'), yes = document.createElement('button'), no = document.createElement('button');
        yes.type = no.type = 'button'; yes.className = 'cf-btn'; no.className = 'cf-btn secondary'; yes.textContent = 'Randevuyu onayla'; no.textContent = 'Vazgeç';
        actions.append(yes,no); card.append(title,info,actions); log.append(card); log.scrollTop = log.scrollHeight;
        no.onclick = () => { if (busy) return; clearCard(); bubble('assistant','Randevu onaylanmadı. Kayıt oluşturulmadı.'); };
        yes.onclick = async () => {
            if (busy) return; setBusy(true); yes.disabled = no.disabled = true;
            try { const r = await post(root.dataset.confirm,{token:booking.token}); clearCard(); bubble('assistant',r.reply || 'Sonuç alınamadı. Randevularım sayfasını kontrol edin.'); }
            catch (e) { clearCard(); bubble('assistant','Bağlantı kesildi. Tekrar rezervasyon yapmadan önce Randevularım sayfasını kontrol edin.'); }
            finally { setBusy(false); }
        };
    }
    form.addEventListener('submit', async e => {
        e.preventDefault(); if (busy || !consent.checked || !message.value.trim()) return;
        const text = message.value.trim(), previous = history.slice(-8); clearCard(); bubble('user',text); message.value = ''; setBusy(true);
        const status = bubble('status','Asistan düşünüyor…',false);
        try { const r = await post(root.dataset.send,{message:text,history:previous,consent:consent.checked}); status.remove(); bubble('assistant',r.reply || 'Yanıt alınamadı.'); if (r.booking) showBooking(r.booking); }
        catch (e) { status.remove(); bubble('assistant','Bağlantı hatası. Oturumunuzu ve AI ayarlarını kontrol edin.'); }
        finally { setBusy(false); message.focus(); }
    });
    root.querySelectorAll('.ai-suggestions button').forEach(button => button.onclick = () => { if (!busy) { message.value = button.textContent; message.focus(); } });
    reset.onclick = () => { if (!busy) start(); };
    start();
})();
