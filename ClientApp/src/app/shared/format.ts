const currency = new Intl.NumberFormat('en-BE', {style: 'currency', currency: 'EUR'});
const dateTime = new Intl.DateTimeFormat('en-BE', {dateStyle: 'short', timeStyle: 'short'});

export function formatCurrency(amount: number): string {
    return currency.format(amount);
}

export function formatDateTime(isoString: string): string {
    return dateTime.format(new Date(isoString));
}
