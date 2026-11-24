import { Router } from "express";
import {
  getPublicPlans,
  checkSlug,
  submitContact,
  registerOrganization,
} from "../../controllers/public/public.controller.js";
import { publicRateLimiter } from "../../middlewares/rateLimiter.middleware.js";

export const publicRouter = Router();

// All public routes are rate-limited
publicRouter.use(publicRateLimiter);

// GET /public/plans  — returns all active plans for the landing pricing page
publicRouter.get("/plans", getPublicPlans);

// GET /public/check-slug?slug=acme  — checks subdomain availability
publicRouter.get("/check-slug", checkSlug);

// POST /public/contact  — landing site contact / demo request
publicRouter.post("/contact", submitContact);

// POST /public/register  — new tenant self-registration flow
publicRouter.post("/register", registerOrganization);
