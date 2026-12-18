<script lang="ts">
	import { enhance } from '$app/forms';
	import { formatAccountType, formatMoney } from '$lib/format';
	import { accountTypes } from '$lib/types';

	let { data, form } = $props();

	let submitting = $state(false);

	// Recomputed automatically whenever data.accounts changes (e.g. after the form action re-runs load).
	let totalsByCurrency = $derived(
		data.accounts.reduce<Record<string, number>>((totals, account) => {
			totals[account.currency] = (totals[account.currency] ?? 0) + account.openingBalance;
			return totals;
		}, {})
	);

	// Note: use:enhance resets the form after a successful submit. Inputs fall back to their
	// defaultValue on reset, so fields with a default need defaultValue as well as value.
	const fieldError = (field: string) => form?.errors?.[field]?.[0];
</script>

<section class="mb-8 flex items-end justify-between">
	<div>
		<h1 class="text-2xl font-semibold">Accounts</h1>
		<p class="text-sm text-stone-500">Where your money lives.</p>
	</div>
	<span
		class={[
			'rounded-full px-3 py-1 text-xs font-medium',
			data.apiOnline ? 'bg-emerald-100 text-emerald-800' : 'bg-red-100 text-red-800'
		]}
	>
		API {data.apiOnline ? 'connected' : 'unreachable'}
	</span>
</section>

{#if data.accounts.length === 0}
	<p class="mb-8 rounded-lg border border-dashed border-stone-300 p-6 text-center text-stone-500">
		No accounts yet. Add your first one below.
	</p>
{:else}
	<div class="mb-8 overflow-hidden rounded-lg border border-stone-200 bg-white">
		<table class="w-full text-sm">
			<thead class="bg-stone-100 text-left text-stone-600">
				<tr>
					<th class="px-4 py-2 font-medium">Name</th>
					<th class="px-4 py-2 font-medium">Type</th>
					<th class="px-4 py-2 text-right font-medium">Opening balance</th>
				</tr>
			</thead>
			<tbody>
				{#each data.accounts as account (account.id)}
					<tr class="border-t border-stone-100">
						<td class="px-4 py-2">{account.name}</td>
						<td class="px-4 py-2 text-stone-600">{formatAccountType(account.type)}</td>
						<td class="px-4 py-2 text-right tabular-nums">
							{formatMoney(account.openingBalance, account.currency)}
						</td>
					</tr>
				{/each}
			</tbody>
			<tfoot class="border-t border-stone-200 bg-stone-50 font-medium">
				{#each Object.entries(totalsByCurrency) as [currency, total] (currency)}
					<tr>
						<td class="px-4 py-2" colspan="2">Total ({currency})</td>
						<td class="px-4 py-2 text-right tabular-nums">{formatMoney(total, currency)}</td>
					</tr>
				{/each}
			</tfoot>
		</table>
	</div>
{/if}

<section class="rounded-lg border border-stone-200 bg-white p-6">
	<h2 class="mb-4 text-lg font-semibold">Add an account</h2>

	{#if form?.created}
		<p class="mb-4 rounded bg-emerald-50 px-3 py-2 text-sm text-emerald-800">
			Added “{form.created}”.
		</p>
	{:else if form?.message}
		<p class="mb-4 rounded bg-red-50 px-3 py-2 text-sm text-red-800">{form.message}</p>
	{/if}

	<form
		method="POST"
		action="?/createAccount"
		class="grid gap-4 sm:grid-cols-2"
		use:enhance={() => {
			submitting = true;
			return async ({ update }) => {
				await update();
				submitting = false;
			};
		}}
	>
		<label class="flex flex-col gap-1 text-sm">
			Name
			<input
				name="name"
				required
				maxlength="100"
				value={form?.values?.name ?? ''}
				class="rounded border border-stone-300 px-3 py-2"
			/>
			{#if fieldError('Name')}<span class="text-red-700">{fieldError('Name')}</span>{/if}
		</label>

		<label class="flex flex-col gap-1 text-sm">
			Type
			<select
				name="type"
				value={form?.values?.type ?? 'checking'}
				class="rounded border border-stone-300 px-3 py-2"
			>
				{#each accountTypes as type (type)}
					<option value={type}>{formatAccountType(type)}</option>
				{/each}
			</select>
			{#if fieldError('Type')}<span class="text-red-700">{fieldError('Type')}</span>{/if}
		</label>

		<label class="flex flex-col gap-1 text-sm">
			Currency
			<input
				name="currency"
				maxlength="3"
				defaultValue="USD"
				value={form?.values?.currency ?? 'USD'}
				class="rounded border border-stone-300 px-3 py-2 uppercase"
			/>
			{#if fieldError('Currency')}<span class="text-red-700">{fieldError('Currency')}</span>{/if}
		</label>

		<label class="flex flex-col gap-1 text-sm">
			Opening balance
			<input
				name="openingBalance"
				type="number"
				step="0.01"
				defaultValue="0"
				value={form?.values?.openingBalance ?? '0'}
				class="rounded border border-stone-300 px-3 py-2"
			/>
		</label>

		<div class="sm:col-span-2">
			<button
				disabled={submitting}
				class="rounded bg-stone-900 px-4 py-2 text-sm font-medium text-white hover:bg-stone-700 disabled:opacity-50"
			>
				{submitting ? 'Saving…' : 'Add account'}
			</button>
		</div>
	</form>
</section>
