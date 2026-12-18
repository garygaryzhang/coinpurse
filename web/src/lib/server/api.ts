import { env } from '$env/dynamic/private';
import type { ProblemDetails } from '$lib/types';

// Only the SvelteKit server talks to the .NET API; the browser never calls it directly.
const baseUrl = env.API_URL ?? 'http://localhost:5080';

export class ApiError extends Error {
	constructor(
		public status: number,
		public problem: ProblemDetails
	) {
		super(problem.detail ?? problem.title ?? `API request failed with status ${status}`);
	}
}

export async function api<T>(
	fetch: typeof globalThis.fetch,
	path: string,
	init?: RequestInit & { json?: unknown }
): Promise<T> {
	const { json, ...rest } = init ?? {};
	const response = await fetch(`${baseUrl}${path}`, {
		...rest,
		headers: {
			accept: 'application/json',
			...(json !== undefined && { 'content-type': 'application/json' }),
			...rest.headers
		},
		body: json !== undefined ? JSON.stringify(json) : rest.body
	});

	if (!response.ok) {
		const problem = (await response.json().catch(() => ({}))) as ProblemDetails;
		throw new ApiError(response.status, problem);
	}

	return (await response.json()) as T;
}
