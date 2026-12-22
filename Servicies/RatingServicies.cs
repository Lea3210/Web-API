using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Repositories;

namespace Servicies
{
    public class RatingServicies : IRatingServicies
    {
        private readonly IRatingRepository _ratingRepository;
        public RatingService(IRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }
        public int AddRating(Rating rating)
        {
            return _ratingRepository.AddRating(rating);
        }
    }
}
