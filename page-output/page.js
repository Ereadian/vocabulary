var vocabulary_collection = [];
var current_state = 0;
var current_item = null;
var remains = 0;

function GetUrlQuery() {
    const rawQuery = window.location.search;
    const result = [];
    if (rawQuery && (rawQuery.length > 0) && (rawQuery.charAt(0) === "?")) {
        const segments = rawQuery.substring(1).split("&");
        const segment_count = segments.length;
        for (let i=0; i<segment_count; i++) {
            const rawSegment = segments[i].trim();
            if (rawSegment.length > 0) {
                const position = rawSegment.indexOf("=");
                let keyLength = 0;
                let valueStart = 0;
                if (position < 0) {
                    valueStart = keyLength = rawSegment.length;                    
                }
                else {
                    keyLength = position;
                    valueStart = position + 1;
                }

                const key = decodeURIComponent(rawSegment.substring(0, keyLength).trim());
                if (key.length < 1) {
                    continue;
                }

                const value = decodeURIComponent(rawSegment.substring(valueStart, rawSegment.length));
                const item = { "key": key, "value": value};
                result.push(item);
            }
        }
    }

    return result;
}

function LoadJsonData(source) {
    let results = [];

    const dates = Object.keys(source);
    const date_count = dates.length;
    for (i = 0; i < date_count; i++) {
        const date_string = dates[i];
        const source_items = source[date_string];
        const item_count = source_items.length;
        for (j = 0; j < item_count; j++) {
            const item = source_items[j];
            const name = item["English"] ?? "" + item["Chinese"] ?? "";
            if (name.charAt[0] === "#") {
                console.log("Skip '" + name + "'");
                continue;
            }

            const translations = item["Translations"];
            const translations_count = translations.length;
            let html = "<ul>";
            for (k = 0; k < translations_count; k++) {
                const translation_item = translations[k];
                const key = Object.keys(translation_item)[0];
                const content = translation_item[key];
                html += `<li><span class="header">${key}</span>: ${content}</li>`;
            }
            html += "</ul>";


            const date = Date.parse(date_string);
            const now = Date.now();
            const MS_PER_DAY = 1000 * 60 * 60 * 24;

            const day_diff = Math.floor(Math.abs(now - date) / MS_PER_DAY);
            const repeat_count = (day_diff > 30) ? 1 : (day_diff > 5) ? 3 : 5;
            const final_item = {
                "date": date,
                "vocabulary": name,
                "content": html,
                "repeat": repeat_count,
                "count": repeat_count
            };

            results.push(final_item);
        }
    }

    vocabulary_collection = results;
    remains = results.length;
}

function StartNewVocabulary() {
    current_state = 2;
    $("#content").html("");

    if (remains < 1) {
        $("#vocabulary").html(" ---- finished ----");
        return;
    }

    const initial_position = Math.floor(Math.random() * vocabulary_collection.length);
    let position = initial_position;
    current_item = null;
    do {
        let item = vocabulary_collection[position];
        if (item.count > 0) {
            current_item = item;
            if (--item.count < 1) {
                remains--;
            }

            break;
        }

        position++;
        if (position >= vocabulary_collection.length) {
            position = 0;
        }
    } while (position !== initial_position);

    if (current_item) {
        $("#vocabulary").html(current_item.vocabulary);
        current_state = 1;
    }
}

function ShowContent() {
    $("#content").html(current_item.content);
    current_state = 0;
}

function OnClickBody() {
    switch (current_state) {
        case 0:
            StartNewVocabulary();
            break;
        case 1:
            ShowContent();
            break;
        default:
            remains = vocabulary_collection.length;
            for (i = 0; i < remains; i++) {
                const item = vocabulary_collection[i];
                item.count = item.repeat;
            }

            current_item = null;
            current_state = 0;
            StartNewVocabulary();
            break;
    }
}