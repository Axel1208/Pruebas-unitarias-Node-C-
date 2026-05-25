class InsufficientStockError extends Error {
    constructor(message) {
        super(message);

        this.name = "InsufficientStockError";
    }
}

module.exports = InsufficientStockError;