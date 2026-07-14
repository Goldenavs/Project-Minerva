window.initPasswordStrength = function (passwordInputId) {
    var passwordInput   = document.getElementById(passwordInputId);
    if (!passwordInput) return;

    var strengthWrapper = document.getElementById('strengthWrapper');
    var strengthBar     = document.getElementById('strengthBar');
    var strengthLabel   = document.getElementById('strengthLabel');
    var requirements    = document.getElementById('passwordRequirements');

    if (!strengthWrapper || !strengthBar || !strengthLabel || !requirements) return;

    var rules = [
        { id: 'req-length',  regex: /.{8,}/        },
        { id: 'req-upper',   regex: /[A-Z]/         },
        { id: 'req-lower',   regex: /[a-z]/         },
        { id: 'req-number',  regex: /\d/            },
        { id: 'req-special', regex: /[^a-zA-Z\d\s]/ }
    ];

    var strengthLabels = ['', 'Very Weak', 'Weak', 'Fair', 'Good', 'Strong'];
    var strengthColors = ['rgba(255,255,255,0.4)', '#f87171', '#e8611a', '#f9a826', '#a3e635', '#4ade80'];

    function evaluate(value) {
        var score = 0;
        rules.forEach(function (rule) {
            var el  = document.getElementById(rule.id);
            if (!el) return;
            var met = rule.regex.test(value);
            if (met) { score++; el.classList.add('met'); }
            else     { el.classList.remove('met');       }
        });
        return score;
    }

    passwordInput.addEventListener('input', function () {
        var value = this.value;
        if (value.length === 0) {
            strengthWrapper.classList.remove('visible');
            requirements.classList.remove('visible');
            return;
        }
        strengthWrapper.classList.add('visible');
        requirements.classList.add('visible');

        var score = evaluate(value);
        strengthBar.className         = 'strength-bar-track strength-' + score;
        strengthLabel.textContent     = strengthLabels[score] || '';
        strengthLabel.style.color     = strengthColors[score];
    });

    passwordInput.addEventListener('focus', function () {
        if (this.value.length > 0) requirements.classList.add('visible');
    });

    passwordInput.addEventListener('blur', function () {
        requirements.classList.remove('visible');
    });
};
