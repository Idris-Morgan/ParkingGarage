using System;

namespace ParkingGarage.Entity
{
    public class UserSession
    {
        private int sessionId;
        private int accountId;
        private DateTime createdAt;
        private DateTime expiresAt;
        private bool isRevoked;

        public UserSession(
            int sessionId,
            int accountId,
            DateTime createdAt,
            DateTime expiresAt,
            bool isRevoked)
        {
            if (sessionId < 0)
                throw new ArgumentException("Invalid session ID.");

            if (accountId <= 0)
                throw new ArgumentException("Invalid account ID.");

            if (expiresAt <= createdAt)
                throw new ArgumentException("Invalid session expiration.");

            this.sessionId = sessionId;
            this.accountId = accountId;
            this.createdAt = createdAt;
            this.expiresAt = expiresAt;
            this.isRevoked = isRevoked;
        }

        public int GetSessionId() => sessionId;
        public int GetAccountId() => accountId;
        public DateTime GetCreatedAt() => createdAt;
        public DateTime GetExpiresAt() => expiresAt;
        public bool IsRevoked() => isRevoked;
    }
}
