// Lendify Loan Management Portal JavaScript

document.addEventListener('DOMContentLoaded', function () {
    // Initialize EMI Calculator if elements exist on page
    initEmiCalculator();
    
    // Auto-dismiss alerts after 6 seconds
    const alerts = document.querySelectorAll('.alert-custom-lendify');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 6000);
    });
});

/**
 * Initializes real-time EMI calculation and slider events
 */
function initEmiCalculator() {
    const loanAmountInput = document.getElementById('calcLoanAmount');
    const interestRateInput = document.getElementById('calcInterestRate');
    const tenureYearsInput = document.getElementById('calcTenureYears');

    if (!loanAmountInput || !interestRateInput || !tenureYearsInput) return;

    const displayAmount = document.getElementById('displayAmount');
    const displayRate = document.getElementById('displayRate');
    const displayTenure = document.getElementById('displayTenure');

    const resultEmi = document.getElementById('resultEmi');
    const resultPrincipal = document.getElementById('resultPrincipal');
    const resultInterest = document.getElementById('resultInterest');
    const resultTotal = document.getElementById('resultTotal');

    function calculateEMI() {
        const principal = parseFloat(loanAmountInput.value);
        const annualRate = parseFloat(interestRateInput.value);
        const years = parseFloat(tenureYearsInput.value);

        // Update Slider Labels
        if (displayAmount) displayAmount.textContent = formatCurrency(principal);
        if (displayRate) displayRate.textContent = annualRate.toFixed(1) + '% p.a.';
        if (displayTenure) displayTenure.textContent = years + (years === 1 ? ' Year' : ' Years');

        // EMI Formula Calculation
        const monthlyRate = annualRate / 12 / 100;
        const totalMonths = years * 12;

        let emi = 0;
        if (monthlyRate > 0) {
            emi = (principal * monthlyRate * Math.pow(1 + monthlyRate, totalMonths)) / (Math.pow(1 + monthlyRate, totalMonths) - 1);
        } else {
            emi = principal / totalMonths;
        }

        const totalPayable = emi * totalMonths;
        const totalInterest = totalPayable - principal;

        // Render Results
        if (resultEmi) resultEmi.textContent = formatCurrency(Math.round(emi));
        if (resultPrincipal) resultPrincipal.textContent = formatCurrency(principal);
        if (resultInterest) resultInterest.textContent = formatCurrency(Math.round(totalInterest));
        if (resultTotal) resultTotal.textContent = formatCurrency(Math.round(totalPayable));
    }

    // Attach Input Event Listeners
    loanAmountInput.addEventListener('input', calculateEMI);
    interestRateInput.addEventListener('input', calculateEMI);
    tenureYearsInput.addEventListener('input', calculateEMI);

    // Initial Calculation
    calculateEMI();
}

/**
 * Currency Formatter (INR format)
 */
function formatCurrency(amount) {
    return '₹' + amount.toLocaleString('en-IN');
}

/**
 * Helper to select Loan Product for quick registration pre-fill
 */
function selectLoanProduct(productName, defaultAmount, defaultRate) {
    const calcLoanAmount = document.getElementById('calcLoanAmount');
    const calcInterestRate = document.getElementById('calcInterestRate');
    
    if (calcLoanAmount && calcInterestRate) {
        calcLoanAmount.value = defaultAmount;
        calcInterestRate.value = defaultRate;
        
        // Trigger calculation update
        calcLoanAmount.dispatchEvent(new Event('input'));
        
        // Smooth scroll to calculator
        const calcSection = document.getElementById('calculator-section');
        if (calcSection) {
            calcSection.scrollIntoView({ behavior: 'smooth' });
        }
    }
}
