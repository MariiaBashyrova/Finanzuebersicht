
document.addEventListener("DOMContentLoaded", function () {

    // Все формы, содержащие фильтр периода
    const forms = document.querySelectorAll(
        'form:has(select[name="ZeitraumTyp"])'
    );

    forms.forEach(form => {

        const zeitraumTyp = form.querySelector('[name="ZeitraumTyp"]');
        const jahr = form.querySelector('[name="Jahr"]');
        const monat = form.querySelector('[name="Monat"]');
        const kalenderwoche = form.querySelector('[name="Kalenderwoche"]');
        const vonDatum = form.querySelector('[name="VonDatum"]');
        const bisDatum = form.querySelector('[name="BisDatum"]');

        const jahrBereich = form.querySelector("#jahrBereich");
        const monatBereich = form.querySelector("#monatBereich");
        const wocheBereich = form.querySelector("#wocheBereich");
        const vonDatumBereich = form.querySelector("#vonDatumBereich");
        const bisDatumBereich = form.querySelector("#bisDatumBereich");

        // Показываем только поля, относящиеся к выбранному периоду
        function bereicheAktualisieren() {

            const typ = zeitraumTyp.value;

            jahrBereich.style.display =
                typ === "Zeitraum" ? "none" : "";

            monatBereich.style.display =
                typ === "Monat" ? "" : "none";

            wocheBereich.style.display =
                typ === "Woche" ? "" : "none";

            vonDatumBereich.style.display =
                typ === "Zeitraum" ? "" : "none";

            bisDatumBereich.style.display =
                typ === "Zeitraum" ? "" : "none";
        }
        // Обновляем текст выбранных счетов
        function kontoAuswahlAktualisieren() {

            const kontoCheckboxen = document.querySelectorAll(".konto-checkbox");
            const ausgewaehlteKonten = document.querySelectorAll(".konto-checkbox:checked");
            const auswahlText = document.querySelector("#kontenAuswahlText");

            if (!auswahlText) return;

            if (ausgewaehlteKonten.length === kontoCheckboxen.length) {
                auswahlText.value = "Alle Konten";
            } else {
                auswahlText.value = `${ausgewaehlteKonten.length} Konten ausgewählt`;
            }
        }
        // Обработка выбора всех счетов
        const alleKonten = document.querySelector("#alleKonten");
        const kontoCheckboxen = document.querySelectorAll(".konto-checkbox");
        const kontenUebernehmen = document.querySelector("#kontenUebernehmen");

        if (alleKonten) {
            alleKonten.addEventListener("change", function () {

                kontoCheckboxen.forEach(checkbox => {
                    checkbox.checked = alleKonten.checked;
                });

                kontoAuswahlAktualisieren();
            });
        }

        // Обработка выбора отдельных счетов
        kontoCheckboxen.forEach(checkbox => {
            checkbox.addEventListener("change", function () {

                alleKonten.checked =
                    kontoCheckboxen.length > 0 &&
                    document.querySelectorAll(".konto-checkbox:checked").length === kontoCheckboxen.length;

                kontoAuswahlAktualisieren();
            });
        });

        // При открытии страницы устанавливаем правильное состояние
        if (alleKonten) {
            alleKonten.checked =
                kontoCheckboxen.length > 0 &&
                document.querySelectorAll(".konto-checkbox:checked").length === kontoCheckboxen.length;
        }

        kontoAuswahlAktualisieren();

        // При нажатии «Übernehmen» обновляем текст
        if (kontenUebernehmen) {
            kontenUebernehmen.addEventListener("click", function () {
                

                kontoAuswahlAktualisieren();

                requestSubmit();
                
            });
        }

        // Обработка выбора категорий
        const alleKategorien = document.querySelector("#alleKategorien");
        const kategorieCheckboxen = document.querySelectorAll(".kategorie-checkbox");
        const kategorienUebernehmen = document.querySelector("#kategorienUebernehmen");

        // Выбрать или снять все категории
        if (alleKategorien) {
            alleKategorien.addEventListener("change", function () {
                kategorieCheckboxen.forEach(checkbox => {
                    checkbox.checked = alleKategorien.checked;
                });
                kategorienAuswahlAktualisieren();
            });
        }

        // Обновить состояние флажка "Alle Kategorien"
        function kategorienAuswahlAktualisieren() {
            if (!alleKategorien) return;

            const ausgewaehlt = document.querySelectorAll(
                ".kategorie-checkbox:checked"
            ).length;

            alleKategorien.checked =
                kategorieCheckboxen.length > 0 &&
                ausgewaehlt === kategorieCheckboxen.length;

            alleKategorien.indeterminate =
                ausgewaehlt > 0 &&
                ausgewaehlt < kategorieCheckboxen.length;
        }

        // При выборе отдельных категорий
        kategorieCheckboxen.forEach(checkbox => {
            checkbox.addEventListener("change", kategorienAuswahlAktualisieren);
        });

        // Кнопка Übernehmen
        if (kategorienUebernehmen) {
            kategorienUebernehmen.addEventListener("click", function () {
                form.requestSubmit();
            });
        }

        kategorienAuswahlAktualisieren();
        // Перед отправкой формы сохраняем выбранные счета и категории
        function auswahlVorbereiten() {

            const filter = [
                {
                    checkbox: ".konto-checkbox",
                    container: "kontoFilterInputs",
                    parameter: "AusgewaehlteKontoIds"
                },
                {
                    checkbox: ".kategorie-checkbox",
                    container: "kategorieFilterInputs",
                    parameter: "AusgewaehlteKategorieIds"
                }
            ];

            filter.forEach(item => {

                const container = form.querySelector(
                    "#" + item.container
                );

                if (!container) return;

                container.innerHTML = "";

                document.querySelectorAll(
                    item.checkbox + ":checked"
                ).forEach(checkbox => {

                    const input = document.createElement("input");

                    input.type = "hidden";
                    input.name = item.parameter;
                    input.value = checkbox.value;

                    container.appendChild(input);
                });
            });
        }

        // При любой отправке формы сохраняем выбранные фильтры
        form.addEventListener("submit", function () {
            auswahlVorbereiten();
        });

        // Автоматическое применение обычных фильтров
        zeitraumTyp.addEventListener("change", function () {
            bereicheAktualisieren();

            if (zeitraumTyp.value !== "Zeitraum") {
                form.requestSubmit();
            }
        });

        [jahr, monat, kalenderwoche].forEach(element => {
            if (element) {
                element.addEventListener("change", function () {
                    form.requestSubmit();
                });
            }
        });

        // Свободный период применяем, только если обе даты заполнены
        function zeitraumPruefen() {

            if (!vonDatum.value || !bisDatum.value) {
                return;
            }

            if (vonDatum.value > bisDatum.value) {
                return;
            }

            form.requestSubmit();
        }

        if (vonDatum && bisDatum) {
            vonDatum.addEventListener("change", zeitraumPruefen);
            bisDatum.addEventListener("change", zeitraumPruefen);
        }

        // Начальное отображение полей
        bereicheAktualisieren();

    });

});
