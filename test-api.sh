#!/bin/bash

# Car Dealership API Testing Script
BASE_URL="https://localhost:7000/api"

echo "🚗 Car Dealership Management System - API Testing"
echo "=================================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to make API calls
api_call() {
    local method=$1
    local endpoint=$2
    local data=$3
    local headers=$4
    
    if [ -n "$data" ]; then
        curl -k -X $method "$BASE_URL$endpoint" \
             -H "Content-Type: application/json" \
             $headers \
             -d "$data" \
             -w "\nHTTP Status: %{http_code}\n"
    else
        curl -k -X $method "$BASE_URL$endpoint" \
             -H "Content-Type: application/json" \
             $headers \
             -w "\nHTTP Status: %{http_code}\n"
    fi
}

echo -e "${YELLOW}1. Testing Public Endpoints${NC}"
echo "----------------------------------------"

echo "📋 Getting all vehicles..."
api_call "GET" "/vehicles"

echo -e "\n📋 Getting vehicle details (ID: 1)..."
api_call "GET" "/vehicles/1"

echo -e "\n📋 Getting vehicles with filters..."
api_call "GET" "/vehicles?make=Toyota&minPrice=20000&maxPrice=50000"

echo -e "\n${YELLOW}2. Testing Customer Registration${NC}"
echo "----------------------------------------"

echo "📝 Requesting registration OTP..."
api_call "POST" "/auth/request-registration-otp" '{
  "email": "testcustomer@example.com",
  "password": "Password123!",
  "firstName": "Test",
  "lastName": "Customer"
}'

echo -e "\n${RED}⚠️  IMPORTANT: Check the console output for the OTP code!${NC}"
echo -e "${YELLOW}   Then run the registration with the OTP code:${NC}"
echo -e "   curl -k -X POST '$BASE_URL/auth/register?otpCode=XXXXXX' \\"
echo -e "        -H 'Content-Type: application/json' \\"
echo -e "        -d '{\"email\":\"testcustomer@example.com\",\"password\":\"Password123!\",\"firstName\":\"Test\",\"lastName\":\"Customer\"}'"

echo -e "\n${YELLOW}3. Testing Admin Login${NC}"
echo "----------------------------------------"

echo "🔐 Requesting login OTP for admin..."
api_call "POST" "/auth/request-otp" '{
  "email": "admin@dealership.com",
  "password": "Admin123!"
}'

echo -e "\n${RED}⚠️  IMPORTANT: Check the console output for the OTP code!${NC}"
echo -e "${YELLOW}   Then run the login with the OTP code:${NC}"
echo -e "   curl -k -X POST '$BASE_URL/auth/login' \\"
echo -e "        -H 'Content-Type: application/json' \\"
echo -e "        -d '{\"email\":\"admin@dealership.com\",\"otpCode\":\"XXXXXX\",\"action\":\"Login\"}'"

echo -e "\n${YELLOW}4. Testing with JWT Token${NC}"
echo "----------------------------------------"

echo -e "${GREEN}✅ To test authenticated endpoints:${NC}"
echo "1. Complete the admin login above to get a JWT token"
echo "2. Use the token in subsequent requests:"
echo "   -H 'Authorization: Bearer YOUR_JWT_TOKEN'"

echo -e "\n${YELLOW}Example authenticated requests:${NC}"
echo "📋 Get all customers (Admin only):"
echo "curl -k -X GET '$BASE_URL/admin/customers' -H 'Authorization: Bearer YOUR_TOKEN'"

echo -e "\n📋 Get all purchases (Admin only):"
echo "curl -k -X GET '$BASE_URL/purchases/all' -H 'Authorization: Bearer YOUR_TOKEN'"

echo -e "\n📋 Get system statistics (Admin only):"
echo "curl -k -X GET '$BASE_URL/admin/statistics' -H 'Authorization: Bearer YOUR_TOKEN'"

echo -e "\n${GREEN}🎉 Testing Complete!${NC}"
echo "Check the application console for OTP codes and detailed logs."
