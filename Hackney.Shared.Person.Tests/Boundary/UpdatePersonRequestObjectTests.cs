using AutoFixture;
using FluentAssertions;
using Hackney.Shared.Person.Boundary.Request;
using Hackney.Shared.Person.Domain;
using Hackney.Shared.Person.Factories;
using System.Collections.Generic;
using Xunit;

namespace Hackney.Shared.Person.Tests.Boundary
{
    public class UpdatePersonRequestObjectTests
    {
        [Fact]
        public void ToDatabaseTestNullSubObjectsCreatesNull()
        {
            var result = (new UpdatePersonRequestObject()).ToDatabase();
            result.Tenures.Should().BeNull();
            result.AdditionalNeeds.Should().BeNull();
        }

        [Fact]
        public void ToDatabaseTestSubObjectsAreEqual()
        {
            var request = new Fixture().Create<UpdatePersonRequestObject>();
            var result = request.ToDatabase();
            result.Tenures.Should().BeEquivalentTo(request.Tenures);
            result.AdditionalNeeds.Should().BeEquivalentTo(request.AdditionalNeeds);
        }

        [Fact]
        public void AdditionalNeedsCodesAreUppercasedOnUpdate()
        {
            var request = new UpdatePersonRequestObject
            {
                AdditionalNeeds = new List<AdditionalNeed>
                {
                    new AdditionalNeed
                    {
                        Category = new AdditionalNeedItem { Code = "cat_1", Value = "Dummy Category" },
                        Attribute = new AdditionalNeedItem { Code = "attr_1", Value = "Dummy Attribute" },
                        AttributeValue = new AdditionalNeedItem { Code = "val_1", Value = "Dummy Value" },
                        IsVisible = false
                    }
                }
            };

            var expected = new[]
            {
                new AdditionalNeed
                {
                    Category = new AdditionalNeedItem { Code = "CAT_1", Value = "Dummy Category" },
                    Attribute = new AdditionalNeedItem { Code = "ATTR_1", Value = "Dummy Attribute" },
                    AttributeValue = new AdditionalNeedItem { Code = "VAL_1", Value = "Dummy Value" },
                    IsVisible = false
                }
            };

            request.AdditionalNeeds.Should().BeEquivalentTo(expected);

            var dbEntity = request.ToDatabase();
            dbEntity.AdditionalNeeds.Should().BeEquivalentTo(expected);
        }
    }
}
