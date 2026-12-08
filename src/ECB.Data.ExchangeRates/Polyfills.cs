// Copyright (c) 2023+ Maurizio Basaglia
//
// Permission is hereby granted, free of charge, to any person
// obtaining a copy of this software and associated documentation
// files (the "Software"), to deal in the Software without
// restriction, including without limitation the rights to use,
// copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the
// Software is furnished to do so, subject to the following
// conditions:
//
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
// HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
// WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
// FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
// OTHER DEALINGS IN THE SOFTWARE.

#if !NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
#if !NETSTANDARD2_1 && !NET5_0_OR_GREATER
using System.Xml.Linq;
#endif

namespace ECB.Data.ExchangeRates;

internal static class Polyfills
{
#if !NETSTANDARD2_1 && !NETCOREAPP2_0_OR_GREATER
	extension(XDocument)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Task<XDocument> LoadAsync(Stream stream, LoadOptions options, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return Task.FromResult(XDocument.Load(stream, options));
		}
	}

	extension<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TValue? GetValueOrDefault(TKey key)
		{
			return dictionary.TryGetValue(key, out var value) ? value : default;
		}
	}
#endif

#if !NET5_0_OR_GREATER
	extension(HttpContent httpContent)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task<Stream> ReadAsStreamAsync(CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return await httpContent.ReadAsStreamAsync();
		}
	}
#endif

#if !NET6_0_OR_GREATER
	extension(ArgumentNullException)
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ThrowIfNull(
			[NotNull] object? argument,
			[CallerArgumentExpression(nameof(argument))]
			string? paramName = null
		)
		{
			if (argument is null) throw new ArgumentNullException(paramName);
		}
	}
#endif
}
#endif
