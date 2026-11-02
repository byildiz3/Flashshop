const priceFormatter = new Intl.NumberFormat('tr-TR', {style:'currency',currency:'TRY'})

export function formatPrice(price:number) : string {
    return priceFormatter.format(price);
}