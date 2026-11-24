/**
 * Public controller — unauthenticated endpoints consumed by the landing site.
 * - GET  /public/plans         → pricing page
 * - GET  /public/check-slug    → subdomain availability
 * - POST /public/contact       → contact / demo request form
 * - POST /public/register      → new tenant self-registration
 */

import Plans from "../../models/Subscription/Plan.model.js";
import Organization from "../../models/Organizations/Organization.model.js";
import { successResponse, errorResponse } from "../../utils/response.utils.js";
import * as organizationService from "../../services/oraganization/organization.service.js";

// ─── GET /public/plans ────────────────────────────────────────────────────────
export const getPublicPlans = async (req, res, next) => {
  try {
    const plans = await Plans.findAll({
      where: { status: "ACTIVE" },
      attributes: [
        "id",
        "name",
        "price",
        "duration",
        "durationType",
        "features",
        "employmentLimit",
      ],
      order: [["price", "ASC"]],
    });

    // Shape for the landing pricing cards
    const shaped = plans.map((p) => ({
      id: p.id,
      name: p.name,
      price_monthly:
        p.durationType === "MONTH"
          ? Number(p.price)
          : Math.round(Number(p.price) / 12),
      price_yearly:
        p.durationType === "YEAR"
          ? Number(p.price)
          : Number(p.price) * 12 * 0.83, // 17% yearly discount
      max_users: p.employmentLimit,
      features: Array.isArray(p.features)
        ? p.features
        : Object.entries(p.features || {})
            .filter(([, v]) => v === true || typeof v === "string")
            .map(([k]) => k.replace(/_/g, " ")),
      popular: p.name?.toLowerCase() === "pro",
      cta:
        p.name?.toLowerCase() === "enterprise" ? "Contact Sales" : "Start Free Trial",
    }));

    return successResponse(res, { plans: shaped }, "Plans fetched successfully");
  } catch (error) {
    next(error);
  }
};

// ─── GET /public/check-slug?slug=acme ────────────────────────────────────────
export const checkSlug = async (req, res, next) => {
  try {
    const { slug } = req.query;

    if (!slug || typeof slug !== "string") {
      return errorResponse(res, "slug query param is required", 400);
    }

    // Basic validation: 3–30 lowercase alphanumeric + hyphens, no leading/trailing hyphen
    const slugRegex = /^[a-z0-9][a-z0-9-]{1,28}[a-z0-9]$/;
    if (!slugRegex.test(slug)) {
      return successResponse(
        res,
        { available: false, reason: "Invalid format" },
        "Slug checked"
      );
    }

    // Reserved slugs that cannot be registered
    const reserved = [
      "app", "api", "admin", "www", "mail", "smtp", "support",
      "help", "docs", "status", "blog", "crystal",
    ];
    if (reserved.includes(slug.toLowerCase())) {
      return successResponse(
        res,
        { available: false, reason: "Reserved" },
        "Slug checked"
      );
    }

    const existing = await Organization.findOne({ where: { domain: slug } });
    return successResponse(
      res,
      { available: !existing },
      "Slug checked"
    );
  } catch (error) {
    next(error);
  }
};

// ─── POST /public/contact ─────────────────────────────────────────────────────
export const submitContact = async (req, res, next) => {
  try {
    const { name, email, company, inquiry_type, message } = req.body;

    // Minimal validation
    if (!name?.trim() || !email?.trim() || !message?.trim()) {
      return errorResponse(res, "name, email and message are required", 400);
    }
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      return errorResponse(res, "Invalid email address", 400);
    }

    // Log to console for now; in production wire to a support ticket model or email
    console.log("[Contact Form]", {
      name,
      email,
      company: company || "—",
      inquiry_type: inquiry_type || "General",
      message,
      receivedAt: new Date().toISOString(),
    });

    // TODO: persist to a ContactRequest / SupportTicket table in the Master DB
    // TODO: send notification email to the platform team via nodemailer / brevo

    return successResponse(
      res,
      null,
      "Thank you! We'll get back to you within 24 hours.",
      201
    );
  } catch (error) {
    next(error);
  }
};

// ─── POST /public/register ────────────────────────────────────────────────────
// Lightweight registration from the landing site (no file uploads).
// Delegates to the existing organizationService after shaping the payload.
export const registerOrganization = async (req, res, next) => {
  try {
    const {
      company_name,
      slug,
      owner_name,
      email,
      password,
      plan,
    } = req.body;

    // Basic validation
    const missing = ["company_name", "slug", "owner_name", "email", "password"].filter(
      (k) => !req.body[k]?.trim()
    );
    if (missing.length) {
      return errorResponse(res, `Missing required fields: ${missing.join(", ")}`, 400);
    }
    if (password.length < 8) {
      return errorResponse(res, "Password must be at least 8 characters", 400);
    }

    // Check slug availability before hitting the service
    const reserved = [
      "app", "api", "admin", "www", "mail", "smtp", "support",
      "help", "docs", "status", "blog", "crystal",
    ];
    if (reserved.includes(slug.toLowerCase())) {
      return errorResponse(res, "This subdomain is reserved and cannot be used", 400);
    }
    const existing = await Organization.findOne({ where: { domain: slug } });
    if (existing) {
      return errorResponse(res, "This subdomain is already taken", 409);
    }

    // Shape payload to match the existing organizationService contract
    const payload = {
      name: company_name,
      domain: slug,
      industry: "Other",
      selectedPlan: plan || "Pro",
      owner: {
        name: owner_name,
        email,
        password,
      },
      profile: {},
      legal: {},
    };

    const response = await organizationService.registerOrganization(payload);

    if (response.success) {
      return successResponse(
        res,
        {
          workspace_url: `https://${slug}.crystal.com`,
          ...response.data,
        },
        "Workspace created successfully!",
        201
      );
    }
    return errorResponse(res, response.message, response.status || 400);
  } catch (error) {
    next(error);
  }
};
