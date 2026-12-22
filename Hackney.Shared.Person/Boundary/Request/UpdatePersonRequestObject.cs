using Hackney.Shared.Person.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hackney.Shared.Person.Boundary.Request
{
    public class UpdatePersonRequestObject
    {
        public Title? Title { get; set; }

        public Title? PreferredTitle { get; set; }

        public string PreferredFirstName { get; set; }

        public string PreferredMiddleName { get; set; }

        public string PreferredSurname { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string Surname { get; set; }

        public string PlaceOfBirth { get; set; }

        public DateTime? DateOfBirth { get; set; }
        private IEnumerable<AdditionalNeed> _additionalNeeds;

        public IEnumerable<TenureDetails> Tenures { get; set; }

        public IEnumerable<AdditionalNeed> AdditionalNeeds
        {
            get => _additionalNeeds;
            set => _additionalNeeds = value?.Select(NormalizeAdditionalNeed).ToList();
        }

        internal static AdditionalNeed NormalizeAdditionalNeed(AdditionalNeed need)
        {
            if (need == null) return null;

            return new AdditionalNeed
            {
                Category = NormalizeItem(need.Category),
                Attribute = NormalizeItem(need.Attribute),
                AttributeValue = NormalizeItem(need.AttributeValue),
                IsVisible = need.IsVisible
            };
        }

        private static AdditionalNeedItem NormalizeItem(AdditionalNeedItem item)
        {
            if (item == null) return null;

            return new AdditionalNeedItem
            {
                Code = item.Code?.ToUpperInvariant(),
                Value = item.Value
            };
        }
        public DateTime? DateOfDeath { get; set; }

    }
}
