using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Krypton.Toolkit.Suite.Extended.Dialogs;

namespace CSIMS.BusinessLogic.Validator
{
    /// <summary>
    /// Centralized, extensible and thread-safe regex validation hub for CSIMS.
    /// - Register and manage named regex patterns.
    /// - Uses precompiled, cached Regex with a uniform timeout.
    /// - Provides Validate/TryMatch and simple convenience wrappers.
    /// - Backward-compatible wrappers kept for existing call sites.
    /// </summary>
    public class EntryValidator
    {
        // Pattern keys (use UPPER_SNAKE_CASE for consistency)
        private const string KeyUkPostcode = "UK_POSTCODE";
        private const string KeyEmail = "EMAIL_SIMPLE";
        private const string KeyPhone = "PHONE_GENERIC";
        private const string KeyIban = "IBAN_PRAGMATIC";

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromMilliseconds(100);

        // Store pattern specifications (pattern + options + timeout)
        private static readonly ConcurrentDictionary<string, RegexSpec> _specs =
            new ConcurrentDictionary<string, RegexSpec>(StringComparer.Ordinal);

        // Cache compiled Regex instances by key
        private static readonly ConcurrentDictionary<string, Regex> _cache =
            new ConcurrentDictionary<string, Regex>(StringComparer.Ordinal);

        static EntryValidator()
        {
            // Built-in patterns (pragmatic, not exhaustive). Extend as needed via Register.

            // UK Postcode (keeps your original logic, whitespace tolerant)
            Register(
                KeyUkPostcode,
                @"^([Gg][Ii][Rr]\s?0[Aa]{2})|((([A-Za-z][0-9]{1,2})|(([A-Za-z][A-HJ-Ya-hj-y][0-9]{1,2})|(([A-Za-z][0-9][A-Za-z])|([A-Za-z][A-HJ-Ya-hj-y][0-9]?[A-Za-z]))))\s?[0-9][A-Za-z]{2})$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled);

            // Email (simple and pragmatic)
            Register(
                KeyEmail,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled | RegexOptions.IgnoreCase);

            // Generic phone (digits, spaces, hyphens, parentheses, optional +, basic length guard)
            Register(
                KeyPhone,
                @"^\+?[0-9\s\-\(\)]{7,20}$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled);

            // IBAN (pragmatic: country code, 2 check digits, then alphanumerics; allows optional spaces)
            Register(
                KeyIban,
                @"^[A-Z]{2}\d{2}(?:\s?[A-Z0-9]){11,30}$",
                RegexOptions.CultureInvariant | RegexOptions.Compiled | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Adds or replaces a named regex pattern in the hub.
        /// Clears any compiled cache for the same key to ensure consistency.
        /// </summary>
        public static void Register(string key, string pattern, RegexOptions options, TimeSpan? timeout = null)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key is required.", nameof(key));
            if (string.IsNullOrEmpty(pattern)) throw new ArgumentException("Pattern is required.", nameof(pattern));

            var spec = new RegexSpec(pattern, NormalizeOptions(options), timeout ?? DefaultTimeout);
            _specs.AddOrUpdate(key, spec, (_, __) => spec);
            _cache.TryRemove(key, out _); // Invalidate compiled cache
        }

        /// <summary>
        /// Removes a named regex pattern and its compiled cache.
        /// </summary>
        public static bool Unregister(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;
            var removed = _specs.TryRemove(key, out _);
            _cache.TryRemove(key, out _);
            return removed;
        }

        /// <summary>
        /// Returns true if the named pattern exists.
        /// </summary>
        public static bool Contains(string key) => !string.IsNullOrWhiteSpace(key) && _specs.ContainsKey(key);

        /// <summary>
        /// Returns read-only list of registered keys (snapshot).
        /// </summary>
        public static IReadOnlyCollection<string> Keys => _specs.Keys.ToArray();

        /// <summary>
        /// High-level validation method. Returns true if input matches the named pattern.
        /// Optional maxLength to constrain input for safety.
        /// </summary>
        public static bool Validate(string key, string input, int maxLength = 4096)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(input)) return false;
            if (maxLength > 0 && input.Length > maxLength) return false;

            var regex = GetOrCompile(key);
            return regex != null && regex.IsMatch(input);
        }

        /// <summary>
        /// Try to match the named pattern; returns false if no match or key/pattern missing.
        /// </summary>
        public static bool TryMatch(string key, string input, out Match match, int maxLength = 4096)
        {
            match = Match.Empty;
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(input)) return false;
            if (maxLength > 0 && input.Length > maxLength) return false;

            var regex = GetOrCompile(key);
            if (regex == null) return false;

            match = regex.Match(input);
            return match.Success;
        }

        /// <summary>
        /// Ad-hoc utility when you don't need to register a pattern.
        /// </summary>
        public static bool IsMatch(string pattern, string input, RegexOptions options = RegexOptions.None, TimeSpan? timeout = null, int maxLength = 4096)
        {
            if (string.IsNullOrEmpty(pattern) || string.IsNullOrEmpty(input)) return false;
            if (maxLength > 0 && input.Length > maxLength) return false;

            var normalized = NormalizeOptions(options);
            return Regex.IsMatch(input, pattern, normalized, timeout ?? DefaultTimeout);
        }

        // Backward-compatible wrapper
        public static bool IsValidUKPostcode(string postcode)
        {
            return Validate(KeyUkPostcode, postcode);
        }

        // Convenience wrappers
        public static bool IsValidEmail(string email)
        {
            return Validate(KeyEmail, email, maxLength: 2048);
        }

        public static bool IsValidPhone(string phone)
        {
            return Validate(KeyPhone, phone, maxLength: 64);
        }

        public static bool IsValidIban(string iban)
        {
            // IBANs can be long; keep a sensible cap
            return Validate(KeyIban, iban, maxLength: 64);
        }

        /// <summary>
        /// UI concern kept for backward compatibility. Prefer handling exceptions at the call site.
        /// </summary>
        public static void HandleExceptionWithDialog(Exception ex, string title, bool showDetails, bool showCopyButton)
        {
            var exceptionDialog = new KryptonExceptionCaptureDialog(ex, title, showDetails, showCopyButton);
            exceptionDialog.ShowDialog();
        }

        private static Regex GetOrCompile(string key)
        {
            Regex cached;
            if (_cache.TryGetValue(key, out cached)) return cached;

            RegexSpec spec;
            if (!_specs.TryGetValue(key, out spec)) return null;

            var compiled = new Regex(spec.Pattern, spec.Options, spec.Timeout);
            _cache[key] = compiled;
            return compiled;
        }

        private static RegexOptions NormalizeOptions(RegexOptions options)
        {
            // Enforce safe defaults across all patterns.
            var normalized = options | RegexOptions.CultureInvariant;
            if ((normalized & RegexOptions.Compiled) == 0)
            {
                normalized |= RegexOptions.Compiled;
            }
            return normalized;
        }

        private struct RegexSpec
        {
            public readonly string Pattern;
            public readonly RegexOptions Options;
            public readonly TimeSpan Timeout;

            public RegexSpec(string pattern, RegexOptions options, TimeSpan timeout)
            {
                Pattern = pattern;
                Options = options;
                Timeout = timeout;
            }
        }
    }
}