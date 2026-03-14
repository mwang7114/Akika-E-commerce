using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebHasaki.Models;
using static WebHasaki.DesignPattern.ReviewService;

namespace WebHasaki.DesignPattern
{
    public interface IReviewService
    {
        ReviewStats GetReviewStats(int productId);
        bool SubmitReview(Review review);
        List<Review> GetReviewList(int productId);
    }

    public class ReviewService : IReviewService
    {
        private readonly DataModel _dataModel;

        public ReviewService()
        {
            _dataModel = new DataModel();
        }

        public ReviewStats GetReviewStats(int productId)
        {
            string sql = @"
            SELECT 
                COUNT(*) AS CommentCount,
                ISNULL(AVG(CAST(Rating AS FLOAT)), 0) AS AverageRating,
                COUNT(CASE WHEN Rating = 5 THEN 1 ELSE NULL END) AS FiveStarCount,
                COUNT(CASE WHEN Rating = 4 THEN 1 ELSE NULL END) AS FourStarCount,
                COUNT(CASE WHEN Rating = 3 THEN 1 ELSE NULL END) AS ThreeStarCount,
                COUNT(CASE WHEN Rating = 2 THEN 1 ELSE NULL END) AS TwoStarCount,
                COUNT(CASE WHEN Rating = 1 THEN 1 ELSE NULL END) AS OneStarCount
            FROM Reviews WHERE ProductID = @ProductID";

            var parameters = new[] { new SqlParameter("@ProductID", productId) };
            var result = _dataModel.get(sql, parameters);

            if (result == null || result.Count == 0 || !(result[0] is ArrayList row))
                return new ReviewStats();

            int commentCount = Convert.ToInt32(row[0] ?? 0);
            return new ReviewStats
            {
                CommentCount = commentCount,
                AverageRating = Convert.ToDouble(row[1] ?? 0),
                FiveStarCount = Convert.ToInt32(row[2] ?? 0),
                FourStarCount = Convert.ToInt32(row[3] ?? 0),
                ThreeStarCount = Convert.ToInt32(row[4] ?? 0),
                TwoStarCount = Convert.ToInt32(row[5] ?? 0),
                OneStarCount = Convert.ToInt32(row[6] ?? 0),
                FiveStarPercentage = commentCount > 0 ? (Convert.ToInt32(row[2]) * 100 / commentCount) : 0,
                FourStarPercentage = commentCount > 0 ? (Convert.ToInt32(row[3]) * 100 / commentCount) : 0,
                ThreeStarPercentage = commentCount > 0 ? (Convert.ToInt32(row[4]) * 100 / commentCount) : 0,
                TwoStarPercentage = commentCount > 0 ? (Convert.ToInt32(row[5]) * 100 / commentCount) : 0,
                OneStarPercentage = commentCount > 0 ? (Convert.ToInt32(row[6]) * 100 / commentCount) : 0
            };
        }

        public bool SubmitReview(Review review)
        {
            string sql = @"
            INSERT INTO Reviews (ProductID, UserID, Rating, Comment, ReviewDate) 
            VALUES (@ProductID, @UserID, @Rating, @Comment, @ReviewDate);
            SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@ProductID", review.ProductId),
                new SqlParameter("@UserID", review.UserId),
                new SqlParameter("@Rating", review.Rating),
                new SqlParameter("@Comment", string.IsNullOrEmpty(review.Comment) ? DBNull.Value : (object)review.Comment),
                new SqlParameter("@ReviewDate", review.ReviewDate)
            };

            object result = _dataModel.executeScalar(sql, parameters);
            if (result != null && int.TryParse(result.ToString(), out int insertedId) && insertedId > 0)
            {
                review.Id = insertedId; // Gán ID mới cho review sau khi chèn thành công
                return true;
            }
            return false;
        }

        public List<Review> GetReviewList(int productId)
        {
            string sql = "SELECT ReviewID, ProductID, UserID, Rating, Comment, ReviewDate FROM Reviews WHERE ProductID = @ProductID ORDER BY ReviewDate DESC";
            var parameters = new[] { new SqlParameter("@ProductID", productId) };
            var reviewsData = _dataModel.get(sql, parameters) ?? new ArrayList();

            var reviewList = new List<Review>();
            foreach (ArrayList row in reviewsData)
            {
                reviewList.Add(new Review
                {
                    Id = Convert.ToInt32(row[0] ?? 0),
                    ProductId = Convert.ToInt32(row[1] ?? 0),
                    UserId = Convert.ToInt32(row[2] ?? 0),
                    Rating = Convert.ToInt32(row[3] ?? 0),
                    Comment = row[4]?.ToString() ?? "",
                    ReviewDate = Convert.ToDateTime(row[5] ?? DateTime.Now)
                });
            }
            return reviewList;
        }
    }

    public class ReviewStats
    {
        public int CommentCount { get; set; }
        public double AverageRating { get; set; }
        public int FiveStarCount { get; set; }
        public int FourStarCount { get; set; }
        public int ThreeStarCount { get; set; }
        public int TwoStarCount { get; set; }
        public int OneStarCount { get; set; }
        public int FiveStarPercentage { get; set; }
        public int FourStarPercentage { get; set; }
        public int ThreeStarPercentage { get; set; }
        public int TwoStarPercentage { get; set; }
        public int OneStarPercentage { get; set; }
    }

    public class ReviewBuilder
    {
        private readonly Review _review;

        public ReviewBuilder()
        {
            _review = new Review();
        }

        public ReviewBuilder SetProductId(int productId)
        {
            _review.ProductId = productId;
            return this;
        }

        public ReviewBuilder SetUserId(int userId)
        {
            _review.UserId = userId;
            return this;
        }

        public ReviewBuilder SetRating(int rating)
        {
            _review.Rating = rating;
            return this;
        }

        public ReviewBuilder SetComment(string comment)
        {
            _review.Comment = comment;
            return this;
        }

        public ReviewBuilder SetReviewDate(DateTime reviewDate)
        {
            _review.ReviewDate = reviewDate;
            return this;
        }

        public Review Build()
        {
            return _review;
        }
    }
}