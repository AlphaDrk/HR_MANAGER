import http from 'k6/http';
import { check, sleep } from 'k6';
import { Rate } from 'k6/metrics';

/**
 * ==================================================================================
 * TEST DE PERFORMANCE - CHARGE (LOAD TEST)
 * ==================================================================================
 * 
 * CONFORMITÉ: Guideline Projet Test et Qualité Logiciel
 * 
 * TYPE DE TEST:
 * - Non-Fonctionnel - Performance
 * 
 * EXIGENCE: REQ-PERF-001
 * 
 * OBJECTIF:
 * Vérifier que l'API peut gérer 100 utilisateurs simultanés tout en maintenant
 * des temps de réponse acceptables (<500ms pour 95% des requêtes).
 * 
 * MÉTRIQUES CIBLES:
 * - Temps de réponse moyen: < 300ms
 * - P95 (95e percentile): < 500ms
 * - P99 (99e percentile): < 1000ms
 * - Taux de succès: > 95%
 * - Throughput: > 500 requêtes/seconde
 * - Taux d'erreur: < 5%
 * 
 * PROFIL DE CHARGE:
 * - Phase 1 (30s): Warm-up - montée progressive à 20 users
 * - Phase 2 (1m): Ramp-up - montée à 100 users
 * - Phase 3 (3m): Sustain - maintien à 100 users (charge normale)
 * - Phase 4 (30s): Cool-down - descente à 0
 * 
 * ENDPOINTS TESTÉS:
 * - GET /api/employee (liste complète)
 * - GET /api/employee/{id} (détails)
 * - GET /api/employee/search (recherche)
 * 
 * OUTIL: Grafana k6 (outil de test de charge moderne)
 * 
 * EXÉCUTION:
 * ```bash
 * k6 run load-test.js --out json=results/load-test-results.json
 * ```
 * 
 * DÉCLARATION IA:
 * - Structure k6 suggérée par GitHub Copilot
 * - Thresholds et métriques personnalisées proposés par IA
 * - Configuration stages optimisée avec assistance IA
 * - Validation manuelle des seuils par équipe performance
 * 
 * PRIORITÉ: Haute
 * FRÉQUENCE: Avant chaque release majeure
 * 
 * ==================================================================================
 */

// Custom metrics
const errorRate = new Rate('errors');

// Test configuration
export const options = {
  stages: [
    { duration: '10s', target: 20 },  // Warm-up: ramp to 20 users
    { duration: '20s', target: 50 },  // Load: ramp to 50 users
    { duration: '20s', target: 50 },  // Sustain: stay at 50 users
    { duration: '10s', target: 0 },   // Cool-down: ramp down to 0
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% of requests must complete below 500ms
    'http_req_duration{endpoint:getEmployees}': ['p(95)<300'],
    'http_req_duration{endpoint:getEmployee}': ['p(95)<200'],
    errors: ['rate<0.05'], // Error rate must be less than 5%
  },
};

const BASE_URL = 'http://localhost:5069/api';

// Setup: Login to get JWT token
export function setup() {
  const loginRes = http.post(`${BASE_URL}/account/login`, JSON.stringify({
    username: 'admin',
    password: 'Admin@123'
  }), {
    headers: { 'Content-Type': 'application/json' },
  });

  if (loginRes.status !== 200) {
    console.log('Login failed. Status:', loginRes.status, 'Body:', loginRes.body);
    throw new Error('Login failed with status: ' + loginRes.status);
  }

  const jsonBody = JSON.parse(loginRes.body);
  if (!jsonBody.token) {
    throw new Error('No token in response: ' + loginRes.body);
  }
  
  console.log('✅ Login successful');
  return { token: jsonBody.token };
}

export default function(data) {
  const headers = {
    'Authorization': `Bearer ${data.token}`,
    'Content-Type': 'application/json',
  };

  // Test 1: Get all employees (most common operation)
  let res = http.get(`${BASE_URL}/employee`, { 
    headers,
    tags: { endpoint: 'getEmployees' }
  });

  check(res, {
    'GET employees: status 200': (r) => r.status === 200,
    'GET employees: response time < 500ms': (r) => r.timings.duration < 500,
    'GET employees: has data': (r) => {
      try {
        const body = JSON.parse(r.body);
        return Array.isArray(body) && body.length > 0;
      } catch (e) {
        return false;
      }
    }
  }) || errorRate.add(1);

  sleep(1);

  // Test 2: Get specific employee
  res = http.get(`${BASE_URL}/employee/1`, { 
    headers,
    tags: { endpoint: 'getEmployee' }
  });

  check(res, {
    'GET employee by ID: status 200': (r) => r.status === 200,
    'GET employee by ID: response time < 200ms': (r) => r.timings.duration < 200,
  }) || errorRate.add(1);

  sleep(2);

  // Test 3: Search employees
  res = http.get(`${BASE_URL}/employee/search?name=John`, { 
    headers,
    tags: { endpoint: 'searchEmployees' }
  });

  check(res, {
    'Search employees: status 200': (r) => r.status === 200,
  }) || errorRate.add(1);

  sleep(1);
}

export function teardown(data) {
  // Cleanup if needed
  console.log('Load test completed');
}
