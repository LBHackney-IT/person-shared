using FluentValidation.TestHelper;
using Hackney.Shared.Person.Boundary.Request.Validation;
using Hackney.Shared.Person.Domain;
using Xunit;

namespace Hackney.Shared.Person.Tests.Boundary.Validation
{
    public class AdditionalNeedValidatorTests
    {
        private readonly AdditionalNeedValidator _sut;

        public AdditionalNeedValidatorTests()
        {
            _sut = new AdditionalNeedValidator();
        }

        private static AdditionalNeed CreateValidModel() => new AdditionalNeed
        {
            Category = new AdditionalNeedItem { Code = "CAT_1", Value = "Dummy Category" },
            Attribute = new AdditionalNeedItem { Code = "ATTR_1", Value = "Dummy Attribute" },
            AttributeValue = new AdditionalNeedItem { Code = "VAL_1", Value = "Dummy Value" }
        };

        [Fact]
        public void ValidAdditionalNeedShouldNotHaveValidationError()
        {
            var result = _sut.TestValidate(CreateValidModel());
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void OptionalAttributeValueCodeShouldNotHaveValidationError(string code)
        {
            var model = CreateValidModel();
            model.AttributeValue.Code = code;

            var result = _sut.TestValidate(model);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void NullCategoryAttributeOrValueShouldError()
        {
            var model = new AdditionalNeed();
            var result = _sut.TestValidate(model);

            result.ShouldHaveValidationErrorFor(x => x.Category);
            result.ShouldHaveValidationErrorFor(x => x.Attribute);
            result.ShouldHaveValidationErrorFor(x => x.AttributeValue);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void EmptyRequiredItemCodeOrValueShouldError(string invalid)
        {
            var model = CreateValidModel();
            model.Category.Code = invalid;
            model.Attribute.Code = invalid;
            model.Attribute.Value = invalid;
            model.AttributeValue.Value = invalid;

            var result = _sut.TestValidate(model);
            result.ShouldHaveValidationErrorFor("Category.Code");
            result.ShouldHaveValidationErrorFor("Attribute.Code");
            result.ShouldHaveValidationErrorFor("Attribute.Value");
            result.ShouldHaveValidationErrorFor("AttributeValue.Value");
        }
    }
}
