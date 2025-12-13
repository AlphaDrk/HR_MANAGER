import http from 'k6/http';
import { check, sleep } from 'k6';
import { Rate } from 'k6/metrics';

/**
 * TEST DE SPIKE - Montée brutale de charge
 * Objectif: Vérifier comment le système gère un pic soudain de trafic
 * Scénario: Trafic normal → Spike brutal → Retour normal
 * 
 * Exemples réels:
 * - Campagne marketing lancée
 * - Notification push envoyée à tous les utilisateurs
 * - Période de paie (tous les employés consultent leurs fiches)
 */

const errorRate = new Rate('errors');

export const options = {
  stages: [
    { duration: '2m', target: 50 },     // Charge normale
    { duration: '30s', target: 500 },   // 🚀 SPIKE! x10 en 30 secondes
    { duration: '3m', target: 500 },    // Maintien du spike
    { duration: '30s', target: 50 },    // Retour rapide à la normale
    { duration: '2m', target: 50 },     // Stabilisation
    { duration: '30s', target: 0 },     // Ramp-down
  ],
  thresholds: {
    http_req_duration: ['p(95)<3000'],  // Plus lenient pendant spike
    errors: ['rate<0.10'],              // Max 10% d'erreurs acceptable
    http_req_failed: ['rate<0.10'],
  },
};

const BASE_URL = 'http://localhost:5069/api';

export function setup() {
  console.log('⚡ Starting Spike Test');
  console.log('🎯 Will spike from 50 to 500 VUs in 30 seconds');
  
  const loginRes = http.post(`${BASE_URL}/account/login`, JSON.stringify({
    email: 'admin@hr.com',
    password: 'Admin123!'
  }), {
    headers: { 'Content-Type': 'application/json' },
  });

  const jsonBody = JSON.parse(loginRes.body);
  return { token: jsonBody.token };
}

export default function(data) {
  const headers = {
    'Authorization': `Bearer ${data.token}`,
    'Content-Type': 'application/json',
  };

  // Pendant un spike, les utilisateurs font souvent la même chose
  // (ex: tout le monde consulte sa fiche de paie)
  const res = http.get(`${BASE_URL}/employee`, { 
    headers,
    tags: { endpoint: 'getEmployees' }
  });

  const checks = check(res, {
    'status is 200 or 503': (r) => r.status === 200 || r.status === 503,
    'not timed out': (r) => r.timings.duration < 10000, // 10s max
  });

  if (!checks) {
    errorRate.add(1);
  }

  // Pendant spike, pas de think time (rafraîchissement rapide)
  sleep(0.5);
}

export function handleSummary(data) {
  console.log('⚡ Spike Test Summary');
  console.log('====================');
  
  const metrics = data.metrics;
  
  // Analyse du comportement pendant le spike
  console.log('\n📊 Key Findings:');
  console.log(`Max Response Time: ${metrics.http_req_duration.values.max.toFixed(2)}ms`);
  console.log(`P95 Response Time: ${metrics.http_req_duration.values['p(95)'].toFixed(2)}ms`);
  console.log(`Error Rate: ${(metrics.errors.values.rate * 100).toFixed(2)}%`);
  
  // Recommandations basées sur résultats
  if (metrics.http_req_duration.values['p(95)'] > 3000) {
    console.log('\n⚠️  RECOMMENDATION: Response times too high during spike');
    console.log('   Consider:');
    console.log('   - Implementing request queuing');
    console.log('   - Adding auto-scaling (horizontal scaling)');
    console.log('   - Caching frequently accessed data');
  }
  
  if (metrics.errors.values.rate > 0.05) {
    console.log('\n⚠️  RECOMMENDATION: Error rate too high');
    console.log('   Consider:');
    console.log('   - Implementing circuit breaker pattern');
    console.log('   - Adding rate limiting per user');
    console.log('   - Queue requests instead of rejecting');
  }
  
  if (metrics.http_req_duration.values['p(95)'] < 1000 && metrics.errors.values.rate < 0.01) {
    console.log('\n✅ EXCELLENT: System handles spike gracefully!');
  }
  
  return {
    'stdout': JSON.stringify(data, null, 2),
  };
}

export function teardown(data) {
  console.log('\n✅ Spike Test Completed');
  console.log('🔍 Check if system recovered to normal performance after spike');
}
