(function () {
    const ad = document.getElementById('Girdi_Ad');
    const kategori = document.getElementById('Girdi_Kategori');
    const fiyat = document.getElementById('Girdi_Fiyat');
    const onizleme = document.getElementById('simge-onizleme');
    const sablonlar = document.getElementById('simge-sablonlari');

    if (!ad || !kategori) {
        return;
    }

    const servisler = new Map();
    document.querySelectorAll('#servis-listesi option').forEach(function (secenek) {
        servisler.set(secenek.value.trim().toLowerCase(), secenek.dataset.kategori);
    });

    function onizlemeyiGuncelle() {
        if (!onizleme || !sablonlar) {
            return;
        }

        const kaynak = sablonlar.content.querySelector('[data-kategori="' + kategori.value + '"]');
        if (!kaynak) {
            return;
        }

        onizleme.className = 'simge buyuk ' + kaynak.dataset.sinif;
        onizleme.innerHTML = kaynak.innerHTML;
    }

    function kategoriyiEslestir() {
        const bulunan = servisler.get(ad.value.trim().toLowerCase());

        if (bulunan) {
            kategori.value = bulunan;
            onizlemeyiGuncelle();
        }
    }

    ad.addEventListener('input', kategoriyiEslestir);
    ad.addEventListener('change', kategoriyiEslestir);
    kategori.addEventListener('change', onizlemeyiGuncelle);

    document.querySelectorAll('[data-servis]').forEach(function (dugme) {
        dugme.addEventListener('click', function () {
            ad.value = dugme.dataset.servis;
            kategoriyiEslestir();

            if (fiyat) {
                fiyat.focus();
            }
        });
    });

    onizlemeyiGuncelle();
})();