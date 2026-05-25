function truncate(text, maxLength, suffix = "...") {

    // Validación
    if (maxLength <= 0) {
        throw new Error("maxLength debe ser mayor que 0");
    }

    // Si el texto es corto
    if (text.length <= maxLength) {
        return text;
    }

    // Cortar texto
    return text.slice(0, maxLength) + suffix;
}

function toSlug(text) {

    return text
        .toLowerCase()
        .trim()
        .replace(/\s+/g, "-")
        .replace(/[^\w-]/g, "");

}
function countWords(text) {

    const limpio = text.trim();

    if (limpio === "") {
        return 0;
    }

    return limpio.split(/\s+/).length;

}

module.exports = {
    truncate,
    toSlug,
    countWords
};