<script lang="ts">
	import './layout.css';
	import favicon from '$lib/assets/favicon.svg';
	import { resolve } from '$app/paths';

	let { children } = $props();
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
	<title>Coinpurse</title>
</svelte:head>

<div class="min-h-screen bg-stone-50 text-stone-900">
	<header class="border-b border-stone-200 bg-white">
		<nav class="mx-auto flex max-w-4xl items-center justify-between px-6 py-4">
			<a href={resolve('/')} class="text-lg font-semibold tracking-tight">🪙 Coinpurse</a>
		</nav>
	</header>

	<main class="mx-auto max-w-4xl px-6 py-8">
		{@render children()}
	</main>
</div>
