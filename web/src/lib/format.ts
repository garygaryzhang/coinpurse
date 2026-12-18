export function formatMoney(amount: number, currency = 'USD') {
	return new Intl.NumberFormat('en-US', { style: 'currency', currency }).format(amount);
}

export function formatAccountType(type: string) {
	return type.replace('_', ' ').replace(/^\w/, (c) => c.toUpperCase());
}
