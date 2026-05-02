import os
import uuid

import httpx
import pytest

BASE_URL = os.getenv("GATEWAY_BASE_URL", "http://localhost:5000")


@pytest.mark.asyncio
async def test_identity_flow():
    email = f"user-{uuid.uuid4()}@example.com"
    phone = "+15551234567"
    password = "P@ssw0rd!123"

    async with httpx.AsyncClient(base_url=BASE_URL, timeout=10) as client:
        register_response = await client.post(
            "/api/auth/register",
            json={"email": email, "phone": phone, "password": password},
        )
        assert register_response.status_code in (200, 201), register_response.text

        login_response = await client.post(
            "/api/auth/login",
            json={"email": email, "password": password},
        )
        assert login_response.status_code == 200, login_response.text
        tokens = login_response.json()

        access_token = tokens.get("accessToken") or tokens.get("AccessToken")
        refresh_token = tokens.get("refreshToken") or tokens.get("RefreshToken")
        assert access_token, "Missing access token"
        assert refresh_token, "Missing refresh token"

        auth_headers = {"Authorization": f"Bearer {access_token}"}

        me_response = await client.get("/api/auth/me", headers=auth_headers)
        assert me_response.status_code == 200, me_response.text

        rate_limit_hits = 0
        for _ in range(15):
            response = await client.get("/api/auth/me", headers=auth_headers)
            if response.status_code == 429:
                rate_limit_hits += 1

        assert rate_limit_hits >= 5, f"Expected 5+ rate limited responses, got {rate_limit_hits}"

        logout_response = await client.post(
            "/api/auth/logout",
            json={"accessToken": access_token},
            headers=auth_headers,
        )
        assert logout_response.status_code in (200, 204), logout_response.text

        post_logout_response = await client.get("/api/auth/me", headers=auth_headers)
        assert post_logout_response.status_code == 401, post_logout_response.text
