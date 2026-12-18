import { fail } from '@sveltejs/kit';
import { api, ApiError } from '$lib/server/api';
import type { Account } from '$lib/types';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ fetch }) => {
	try {
		const [health, accounts] = await Promise.all([
			api<{ status: string; database: string }>(fetch, '/health'),
			api<Account[]>(fetch, '/api/accounts')
		]);
		return { apiOnline: health.database === 'up', accounts };
	} catch (error) {
		console.error('Could not reach the Coinpurse API', error);
		return { apiOnline: false, accounts: [] as Account[] };
	}
};

export const actions: Actions = {
	createAccount: async ({ request, fetch }) => {
		const form = await request.formData();
		const values = {
			name: String(form.get('name') ?? ''),
			type: String(form.get('type') ?? ''),
			currency: String(form.get('currency') ?? 'USD'),
			openingBalance: String(form.get('openingBalance') ?? '0')
		};

		try {
			await api<Account>(fetch, '/api/accounts', {
				method: 'POST',
				json: {
					name: values.name,
					type: values.type,
					currency: values.currency.trim() || null, // blank -> API default (USD)
					openingBalance: Number(values.openingBalance) || 0
				}
			});
			return { created: values.name.trim() };
		} catch (error) {
			if (error instanceof ApiError && (error.status === 400 || error.status === 409)) {
				return fail(error.status, {
					values,
					message: error.problem.detail ?? error.problem.title,
					errors: error.problem.errors ?? {}
				});
			}
			throw error;
		}
	}
};
