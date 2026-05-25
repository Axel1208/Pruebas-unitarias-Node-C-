const { truncate, toSlug,countWords } = require("../StringHelper");

describe("truncate()", () => {

    test("devuelve el texto original si es corto", () => {

        const resultado = truncate("Hola", 10);

        expect(resultado).toBe("Hola");

    });

    test("corta el texto correctamente", () => {

        const resultado = truncate("Hola Mundo", 4);

        expect(resultado).toBe("Hola...");
    });

    test("lanza error si maxLength es 0", () => {

    expect(() => {
        truncate("Hola", 0);
    }).toThrow("maxLength debe ser mayor que 0");

});

});

describe("toSlug()", () => {

    test("convierte texto correctamente", () => {

        const resultado = toSlug("Hola Mundo 2024");

        expect(resultado).toBe("hola-mundo-2024");

    });

    test("elimina caracteres especiales", () => {

        const resultado = toSlug("Hola!! Mundo@@");

        expect(resultado).toBe("hola-mundo");

    });

});

describe("countWords()", () => {

    test("cuenta palabras correctamente", () => {

        expect(countWords("Hola mundo")).toBe(2);

    });

    test("maneja múltiples espacios", () => {

        expect(countWords("Hola    mundo   feliz")).toBe(3);

    });

    test("texto vacío devuelve 0", () => {

        expect(countWords("    ")).toBe(0);

    });

});

