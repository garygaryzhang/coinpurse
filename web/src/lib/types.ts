export const accountTypes = ['checking', 'savings', 'credit_card', 'cash'] as const;
export type AccountType = (typeof accountTypes)[number];

/** Mirrors Coinpurse.Api.Features.Accounts.Account (System.Text.Json uses camelCase). */
export interface Account {
	id: number;
	name: string;
	type: AccountType;
	currency: string;
	openingBalance: number;
	createdAt: string;
}

/** RFC 9457 problem details, as returned by ASP.NET Core for errors. */
export interface ProblemDetails {
	title?: string;
	detail?: string;
	status?: number;
	errors?: Record<string, string[]>;
}
