(function () {
    const hizmet = document.getElementById('HizmetId');
    const tarih = document.getElementById('Tarih');
    const veteriner = document.getElementById('VeterinerId');
    const saat = document.getElementById('Saat');
    const kutu = document.getElementById('uygunSaatler');
    if (!hizmet || !tarih || !veteriner || !saat || !kutu) return;

    function mesaj(metin, sinif) {
        kutu.innerHTML = '';
        const p = document.createElement('p');
        p.className = 'mb-0 ' + sinif;
        p.textContent = metin;
        kutu.appendChild(p);
    }

    async function getir() {
        if (!hizmet.value || !tarih.value) {
            mesaj('Uygun saatleri görmek için hizmet ve tarih seçin.', 'text-muted');
            return;
        }

        mesaj('Yükleniyor...', 'text-muted');

        try {
            const adres = `/api/veterinerler/uygun?hizmetId=${encodeURIComponent(hizmet.value)}&tarih=${encodeURIComponent(tarih.value)}`;
            const yanit = await fetch(adres);

            if (!yanit.ok) {
                const hata = await yanit.json().catch(() => null);
                mesaj(hata && hata.mesaj ? hata.mesaj : 'Saatler alınamadı.', 'text-danger');
                return;
            }

            const liste = await yanit.json();
            if (liste.length === 0) {
                mesaj('Bu tarihte bu hizmet için boş saat yok. Başka bir gün deneyin.', 'text-warning');
                return;
            }

            kutu.innerHTML = '';
            for (const hekim of liste) {
                const baslik = document.createElement('div');
                baslik.className = 'fw-semibold mt-2';
                baslik.textContent = hekim.veterinerAdi;
                kutu.appendChild(baslik);

                const satir = document.createElement('div');
                satir.className = 'd-flex flex-wrap gap-1 mt-1';

                for (const s of hekim.saatler) {
                    const btn = document.createElement('button');
                    btn.type = 'button';
                    btn.className = 'btn btn-sm btn-outline-primary';
                    btn.textContent = s;
                    btn.addEventListener('click', () => {
                        veteriner.value = String(hekim.veterinerId);
                        saat.value = s;
                        kutu.querySelectorAll('button.btn-primary').forEach(b => {
                            b.classList.remove('btn-primary');
                            b.classList.add('btn-outline-primary');
                        });
                        btn.classList.remove('btn-outline-primary');
                        btn.classList.add('btn-primary');
                    });
                    satir.appendChild(btn);
                }
                kutu.appendChild(satir);
            }
        } catch (e) {
            mesaj('Saatler alınamadı.', 'text-danger');
        }
    }

    hizmet.addEventListener('change', getir);
    tarih.addEventListener('change', getir);
    getir();
})();
