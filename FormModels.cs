using System;
using System.Collections.Generic;

namespace ConsoleForms
{
    /// <summary>
    /// Represents the result of a form field validation.
    /// </summary>
    public struct ValidationResult
    {
        /// <summary>
        /// Gets a value indicating whether the validation was successful.
        /// </summary>
        public bool IsValid { get; }

        /// <summary>
        /// Gets the error message if the validation failed.
        /// </summary>
        public string ErrorMessage { get; }

        private ValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// Represents a successful validation result.
        /// </summary>
        public static ValidationResult Success { get; } = new ValidationResult(true, string.Empty);

        /// <summary>
        /// Creates a failed validation result with the specified error message.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <returns>A failed <see cref="ValidationResult"/>.</returns>
        public static ValidationResult Failed(string message) => new ValidationResult(false, message);

        /// <summary>
        /// Returns a string that represents the current validation result.
        /// </summary>
        /// <returns>A string representation of the result.</returns>
        public override string ToString()
        {
            return IsValid ? "Valid" : $"Invalid: {ErrorMessage}";
        }
    }

    /// <summary>
    /// Represents a single field within a <see cref="Form"/>.
    /// </summary>
    public class FormField
    {
        /// <summary>
        /// Gets or sets the programmatic name of the field.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the display description or prompt for the field.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the current string value of the field.
        /// </summary>
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the field input should be hidden (e.g., for passwords).
        /// </summary>
        public bool IsSecret { get; set; }

        /// <summary>
        /// Gets or sets the selectable options for this field, if it is a multiple-choice field.
        /// </summary>
        public List<string>? Options { get; set; }

        /// <summary>
        /// Gets a value indicating whether this field acts as a multiple-choice selection.
        /// </summary>
        public bool IsMultipleChoice => Options != null && Options.Count > 0;

        /// <summary>
        /// Gets or sets the validation function evaluated upon form submission or field update.
        /// </summary>
        public Func<string, ValidationResult>? Validator { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FormField"/> class.
        /// </summary>
        /// <param name="name">The programmatic name of the field.</param>
        /// <param name="description">The optional display description.</param>
        public FormField(string name, string description = "")
        {
            Name = name;
            Description = description;
            Validator = s => ValidationResult.Success;
        }
    }

    /// <summary>
    /// Represents the output of a submitted or cancelled <see cref="Form"/>.
    /// </summary>
    public class FormResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the form was successfully completed and submitted.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets a value indicating whether the form entry was cancelled by the user.
        /// </summary>
        public bool IsCancelled => !IsSuccess;

        /// <summary>
        /// Gets or sets the dictionary of field names and their final values.
        /// </summary>
        public Dictionary<string, string>? Values { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="FormResult"/> class.
        /// </summary>
        /// <param name="success">Indicates if the result is successful.</param>
        /// <param name="values">The dictionary of submitted values, if any.</param>
        public FormResult(bool success, Dictionary<string, string>? values = null)
        {
            IsSuccess = success;
            Values = values ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Creates a cancelled form result.
        /// </summary>
        /// <returns>A <see cref="FormResult"/> representing a cancellation.</returns>
        public static FormResult Cancelled() => new FormResult(false, null);

        /// <summary>
        /// Creates a successful form result with the associated values.
        /// </summary>
        /// <param name="vals">The dictionary of values entered by the user.</param>
        /// <returns>A <see cref="FormResult"/> representing success.</returns>
        public static FormResult Success(Dictionary<string, string> vals) => new FormResult(true, vals);
    }
}
