package api

import (
	"net/http"
	"testing"

	"crystalspace/backend/config"

	"github.com/go-chi/chi/v5"
)

func TestOrganizationalRoutesRegister(t *testing.T) {
	router := SetupRoutes(RouterParams{Config: &config.Config{}})
	endpoints := []struct {
		method string
		path   string
	}{
		{http.MethodGet, "/api/v1/organizational-units"},
		{http.MethodPost, "/api/v1/organizational-units"},
		{http.MethodGet, "/api/v1/organizational-units/12/children"},
		{http.MethodGet, "/api/v1/organizational-units/12/employees"},
		{http.MethodGet, "/api/v1/organizational-tree"},
		{http.MethodPost, "/api/v1/organizational-units/12/leadership/head"},
		{http.MethodPost, "/api/v1/organizational-units/12/leadership/team-lead"},
		{http.MethodPost, "/api/v1/employee-assignments/25/transfer"},
		{http.MethodGet, "/api/v1/reporting-relationships"},
		{http.MethodGet, "/api/v1/organizational-history/recent"},
		{http.MethodGet, "/api/v1/organizational-history/export"},
	}

	for _, endpoint := range endpoints {
		t.Run(endpoint.method+" "+endpoint.path, func(t *testing.T) {
			routeContext := chi.NewRouteContext()
			if !router.Match(routeContext, endpoint.method, endpoint.path) {
				t.Fatalf("route %s %s was not registered", endpoint.method, endpoint.path)
			}
		})
	}
}
